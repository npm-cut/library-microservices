using System.Security.Claims;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Biblioteca.Multas.Clients;
using Biblioteca.Multas.Dtos;
using Biblioteca.Multas.Models;
using Biblioteca.Multas.Repositories;

namespace Biblioteca.Multas.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class MultasController : ControllerBase
{
    private readonly IMultaRepository _multas;
    private readonly INotificacionesClient _notificaciones;
    private readonly IConfiguration _config;

    public MultasController(IMultaRepository multas, INotificacionesClient notificaciones, IConfiguration config)
    {
        _multas = multas;
        _notificaciones = notificaciones;
        _config = config;
    }

    private int? ObtenerUsuarioId()
    {
        var valor = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;
        return int.TryParse(valor, out var id) ? id : null;
    }

    private static bool EstadoValido(string? estado) =>
        estado is null or "Pendiente" or "Pagada" or "Anulada";

    private static MultaResponse Mapear(Multa m) => new()
    {
        Id = m.Id,
        PrestamoId = m.PrestamoId,
        UsuarioId = m.UsuarioId,
        DiasAtraso = m.DiasAtraso,
        MontoDiario = m.MontoDiario,
        Monto = m.Monto,
        Estado = m.Estado,
        MotivoAnulacion = m.MotivoAnulacion,
        FechaCreacion = m.FechaCreacion
    };

    /// <summary>Lista todas las multas (Administrador), con filtros.</summary>
    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Listar([FromQuery] string? estado, [FromQuery] int? usuarioId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (!EstadoValido(estado))
            return Problem(statusCode: 400, title: "Filtro invalido",
                detail: "El estado debe ser Pendiente, Pagada o Anulada.");

        if (page < 1) page = 1;
        pageSize = Math.Clamp(pageSize, 1, 100);

        var (items, total) = await _multas.ListarAsync(estado, usuarioId, page, pageSize);
        Response.Headers["X-Total-Count"] = total.ToString();
        return Ok(items.Select(Mapear));
    }

    /// <summary>Lista las multas del Lector autenticado.</summary>
    [HttpGet("mis")]
    [Authorize(Roles = "Lector")]
    public async Task<IActionResult> ListarMis([FromQuery] string? estado,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var usuarioId = ObtenerUsuarioId();
        if (usuarioId is null) return Unauthorized();

        if (!EstadoValido(estado))
            return Problem(statusCode: 400, title: "Filtro invalido",
                detail: "El estado debe ser Pendiente, Pagada o Anulada.");

        if (page < 1) page = 1;
        pageSize = Math.Clamp(pageSize, 1, 100);

        var (items, total) = await _multas.ListarAsync(estado, usuarioId, page, pageSize);
        Response.Headers["X-Total-Count"] = total.ToString();
        return Ok(items.Select(Mapear));
    }

    /// <summary>Obtiene una multa por su identificador.</summary>
    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Obtener(int id)
    {
        var multa = await _multas.ObtenerPorIdAsync(id);
        if (multa is null)
            return Problem(statusCode: 404, title: "No encontrada", detail: $"No existe la multa {id}.");

        if (!User.IsInRole("Administrador") && multa.UsuarioId != ObtenerUsuarioId())
            return Forbid();

        return Ok(Mapear(multa));
    }

    /// <summary>El Administrador registra el pago de una multa.</summary>
    [HttpPost("{id:int}/pago")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Pagar(int id)
    {
        var multa = await _multas.ObtenerPorIdAsync(id);
        if (multa is null)
            return Problem(statusCode: 404, title: "No encontrada", detail: $"No existe la multa {id}.");
        if (multa.Estado != "Pendiente")
            return Problem(statusCode: 409, title: "Estado invalido",
                detail: $"La multa esta {multa.Estado}, solo se puede pagar una multa Pendiente.");

        multa.Estado = "Pagada";
        await _multas.ActualizarAsync(multa);
        return Ok(Mapear(multa));
    }

    /// <summary>El Administrador anula una multa indicando un motivo.</summary>
    [HttpPost("{id:int}/anulacion")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Anular(int id, [FromBody] AnulacionRequest solicitud)
    {
        var multa = await _multas.ObtenerPorIdAsync(id);
        if (multa is null)
            return Problem(statusCode: 404, title: "No encontrada", detail: $"No existe la multa {id}.");
        if (multa.Estado != "Pendiente")
            return Problem(statusCode: 409, title: "Estado invalido",
                detail: $"La multa esta {multa.Estado}, solo se puede anular una multa Pendiente.");

        multa.Estado = "Anulada";
        multa.MotivoAnulacion = solicitud.Motivo;
        await _multas.ActualizarAsync(multa);
        return Ok(Mapear(multa));
    }

    /// <summary>Registra la multa de un prestamo devuelto con atraso (uso interno, con X-Service-Key).</summary>
    [HttpPost("~/api/v{version:apiVersion}/internal/multas")]
    [AllowAnonymous]
    public async Task<IActionResult> CrearInterna([FromBody] CrearMultaRequest solicitud)
    {
        if (!ClaveInterna.EsValida(Request, _config))
            return Problem(statusCode: 401, title: "No autorizado",
                detail: "Falta o es invalida la cabecera X-Service-Key.");

        if (await _multas.ObtenerPorPrestamoAsync(solicitud.PrestamoId) is not null)
            return Problem(statusCode: 409, title: "Multa duplicada",
                detail: "El prestamo ya tiene una multa registrada.");

        var configuracion = await _multas.ObtenerConfiguracionAsync();
        if (!configuracion.MultaActiva)
            return NoContent(); // Solo rige la suspension por atraso, no hay multa en dinero

        var multa = new Multa
        {
            PrestamoId = solicitud.PrestamoId,
            UsuarioId = solicitud.UsuarioId,
            DiasAtraso = solicitud.DiasAtraso,
            MontoDiario = configuracion.MontoDiario,
            Monto = solicitud.DiasAtraso * configuracion.MontoDiario,
            Estado = "Pendiente",
            FechaCreacion = DateTime.Now
        };
        await _multas.AgregarAsync(multa);

        // Aviso al usuario. Si Notificaciones no responde, la multa igual queda registrada.
        await _notificaciones.EnviarAvisoAsync(multa.UsuarioId, "MultaRegistrada",
            $"Se registro una multa de ${multa.Monto:0} por {multa.DiasAtraso} dias de atraso en el prestamo {multa.PrestamoId}.");

        return Created($"/api/v1/multas/{multa.Id}", Mapear(multa));
    }

    /// <summary>Indica si un usuario tiene multas pendientes (uso interno, con X-Service-Key).</summary>
    [HttpGet("~/api/v{version:apiVersion}/internal/multas/usuarios/{usuarioId:int}/pendientes")]
    [AllowAnonymous]
    public async Task<IActionResult> PendientesInterna(int usuarioId)
    {
        if (!ClaveInterna.EsValida(Request, _config))
            return Problem(statusCode: 401, title: "No autorizado",
                detail: "Falta o es invalida la cabecera X-Service-Key.");

        var (cantidad, monto) = await _multas.ResumenPendientesAsync(usuarioId);
        return Ok(new MultasPendientesResponse
        {
            UsuarioId = usuarioId,
            TienePendientes = cantidad > 0,
            CantidadPendientes = cantidad,
            MontoPendiente = monto
        });
    }
}

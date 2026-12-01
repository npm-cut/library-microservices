using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Biblioteca.Prestamos.Clients;
using Biblioteca.Prestamos.Dtos;
using Biblioteca.Prestamos.Models;
using Biblioteca.Prestamos.Repositories;

namespace Biblioteca.Prestamos.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class PrestamosController : ControllerBase
{
    private const int PlazoDias = 14;
    private const int MaxActivos = 3;

    private readonly IPrestamoRepository _prestamos;
    private readonly ICatalogoClient _catalogo;
    private readonly IMultasClient _multas;
    private readonly IReservasClient _reservas;
    private readonly IConfiguration _config;

    public PrestamosController(IPrestamoRepository prestamos, ICatalogoClient catalogo,
        IMultasClient multas, IReservasClient reservas, IConfiguration config)
    {
        _prestamos = prestamos;
        _catalogo = catalogo;
        _multas = multas;
        _reservas = reservas;
        _config = config;
    }

    private static DateOnly Hoy() => DateOnly.FromDateTime(DateTime.Now);

    private int? ObtenerUsuarioId()
    {
        var valor = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;
        return int.TryParse(valor, out var id) ? id : null;
    }

    private static PrestamoResponse Mapear(Prestamo p, DateOnly hoy)
    {
        var referencia = p.FechaDevolucion ?? hoy;
        return new PrestamoResponse
        {
            Id = p.Id,
            UsuarioId = p.UsuarioId,
            LibroId = p.LibroId,
            FechaPrestamo = p.FechaPrestamo,
            FechaVencimiento = p.FechaVencimiento,
            FechaDevolucion = p.FechaDevolucion,
            Estado = p.Estado,
            Vencido = p.Estado == "Activo" && hoy > p.FechaVencimiento,
            DiasDeAtraso = Math.Max(0, referencia.DayNumber - p.FechaVencimiento.DayNumber)
        };
    }

    /// <summary>El Lector solicita un prestamo.</summary>
    [HttpPost]
    [Authorize(Roles = "Lector")]
    [ProducesResponseType(typeof(PrestamoCreadoResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Solicitar([FromBody] PrestamoRequest solicitud)
    {
        var usuarioId = ObtenerUsuarioId();
        if (usuarioId is null) return Unauthorized();

        var hoy = Hoy();
        var advertencias = new List<string>();

        if (await _prestamos.ContarActivosAsync(usuarioId.Value) >= MaxActivos)
            return Problem(statusCode: 409, title: "Limite de prestamos",
                detail: "Ya tienes 3 prestamos activos.");

        if (await _prestamos.TieneVencidosAsync(usuarioId.Value, hoy))
            return Problem(statusCode: 409, title: "Usuario suspendido",
                detail: "Tienes prestamos vencidos. Devuelvelos para pedir otro.");

        var pendientes = await _multas.TienePendientesAsync(usuarioId.Value);
        if (pendientes == true)
            return Problem(statusCode: 409, title: "Multas pendientes",
                detail: "Tienes multas pendientes. Regularizalas para pedir un prestamo.");
        if (pendientes is null)
            advertencias.Add("No se pudo consultar Multas. El prestamo se creo sin verificar multas pendientes.");

        var stock = await _catalogo.DescontarStockAsync(solicitud.LibroId);
        switch (stock)
        {
            case ResultadoStock.NoEncontrado:
                return Problem(statusCode: 404, title: "Libro no encontrado",
                    detail: $"No existe el libro {solicitud.LibroId}.");
            case ResultadoStock.SinStock:
                return Problem(statusCode: 409, title: "Sin stock",
                    detail: "No hay ejemplares disponibles. Puedes reservar el libro.");
            case ResultadoStock.NoDisponible:
                return Problem(statusCode: 503, title: "Catalogo no disponible",
                    detail: "No se pudo consultar el catalogo. Intenta nuevamente.");
        }

        var prestamo = new Prestamo
        {
            UsuarioId = usuarioId.Value,
            LibroId = solicitud.LibroId,
            FechaPrestamo = hoy,
            FechaVencimiento = hoy.AddDays(PlazoDias),
            Estado = "Activo"
        };

        try
        {
            await _prestamos.AgregarAsync(prestamo);
        }
        catch
        {
            // Si falla al guardar, se devuelve el stock que ya se habia descontado
            await _catalogo.ReponerStockAsync(solicitud.LibroId);
            throw;
        }

        var respuesta = new PrestamoCreadoResponse
        {
            Prestamo = Mapear(prestamo, hoy),
            Advertencias = advertencias
        };
        return Created($"/api/v1/prestamos/{prestamo.Id}", respuesta);
    }

    /// <summary>Lista todos los prestamos (Administrador), con filtros.</summary>
    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Listar([FromQuery] string? estado, [FromQuery] int? usuarioId,
        [FromQuery] bool soloVencidos = false, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (estado is not null && estado != "Activo" && estado != "Devuelto")
            return Problem(statusCode: 400, title: "Filtro invalido", detail: "El estado debe ser Activo o Devuelto.");

        if (page < 1) page = 1;
        pageSize = Math.Clamp(pageSize, 1, 100);
        var hoy = Hoy();

        var (items, total) = await _prestamos.ListarAsync(estado, usuarioId, soloVencidos, hoy, page, pageSize);
        Response.Headers["X-Total-Count"] = total.ToString();
        return Ok(items.Select(p => Mapear(p, hoy)));
    }

    /// <summary>Lista los prestamos del Lector autenticado.</summary>
    [HttpGet("mis")]
    [Authorize(Roles = "Lector")]
    public async Task<IActionResult> ListarMis([FromQuery] string? estado,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var usuarioId = ObtenerUsuarioId();
        if (usuarioId is null) return Unauthorized();

        if (estado is not null && estado != "Activo" && estado != "Devuelto")
            return Problem(statusCode: 400, title: "Filtro invalido", detail: "El estado debe ser Activo o Devuelto.");

        if (page < 1) page = 1;
        pageSize = Math.Clamp(pageSize, 1, 100);
        var hoy = Hoy();

        var (items, total) = await _prestamos.ListarAsync(estado, usuarioId, false, hoy, page, pageSize);
        Response.Headers["X-Total-Count"] = total.ToString();
        return Ok(items.Select(p => Mapear(p, hoy)));
    }

    /// <summary>Obtiene un prestamo por su identificador.</summary>
    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Obtener(int id)
    {
        var prestamo = await _prestamos.ObtenerPorIdAsync(id);
        if (prestamo is null)
            return Problem(statusCode: 404, title: "No encontrado", detail: $"No existe el prestamo {id}.");

        if (!User.IsInRole("Administrador") && prestamo.UsuarioId != ObtenerUsuarioId())
            return Forbid();

        return Ok(Mapear(prestamo, Hoy()));
    }

    /// <summary>El Administrador registra la devolucion.</summary>
    [HttpPost("{id:int}/devolucion")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(DevolucionResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Devolver(int id)
    {
        var prestamo = await _prestamos.ObtenerPorIdAsync(id);
        if (prestamo is null)
            return Problem(statusCode: 404, title: "No encontrado", detail: $"No existe el prestamo {id}.");
        if (prestamo.Estado == "Devuelto")
            return Problem(statusCode: 409, title: "Ya devuelto", detail: "Este prestamo ya fue devuelto.");

        // Primero se repone el stock en Catalogo. Si no responde, no se registra la devolucion.
        if (!await _catalogo.ReponerStockAsync(prestamo.LibroId))
            return Problem(statusCode: 503, title: "Catalogo no disponible",
                detail: "No se pudo reponer el stock. Intenta nuevamente.");

        var hoy = Hoy();
        prestamo.Estado = "Devuelto";
        prestamo.FechaDevolucion = hoy;
        await _prestamos.ActualizarAsync(prestamo);

        var advertencias = new List<string>();
        var atraso = Math.Max(0, hoy.DayNumber - prestamo.FechaVencimiento.DayNumber);

        var multaGenerada = false;
        if (atraso > 0)
        {
            var multa = await _multas.CrearMultaAsync(prestamo.Id, prestamo.UsuarioId, atraso);
            if (multa is null)
                advertencias.Add("No se pudo registrar la sancion en Multas. La devolucion si quedo registrada.");
            else
                multaGenerada = multa.Value;
        }

        var reservaActivada = false;
        var reserva = await _reservas.ActivarSiguienteAsync(prestamo.LibroId);
        if (reserva is null)
            advertencias.Add("No se pudo avisar a Reservas. La devolucion si quedo registrada.");
        else
            reservaActivada = reserva.Value;

        return Ok(new DevolucionResponse
        {
            Prestamo = Mapear(prestamo, hoy),
            DiasDeAtraso = atraso,
            MultaGenerada = multaGenerada,
            ReservaActivada = reservaActivada,
            Advertencias = advertencias
        });
    }

    /// <summary>Prestamos activos proximos a vencer (uso interno, con X-Service-Key).</summary>
    [HttpGet("~/api/v{version:apiVersion}/internal/prestamos/por-vencer")]
    [AllowAnonymous]
    public async Task<IActionResult> PorVencer([FromQuery] int dias = 2)
    {
        if (!ClaveInternaValida())
            return Problem(statusCode: 401, title: "No autorizado",
                detail: "Falta o es invalida la cabecera X-Service-Key.");

        dias = Math.Clamp(dias, 0, 14);
        var hoy = Hoy();
        var items = await _prestamos.ListarPorVencerAsync(hoy, dias);

        return Ok(items.Select(p => new PrestamoPorVencerResponse
        {
            PrestamoId = p.Id,
            UsuarioId = p.UsuarioId,
            LibroId = p.LibroId,
            FechaVencimiento = p.FechaVencimiento,
            DiasRestantes = p.FechaVencimiento.DayNumber - hoy.DayNumber
        }));
    }

    private bool ClaveInternaValida()
    {
        var esperada = _config["Services:Key"];
        if (string.IsNullOrEmpty(esperada)) return false;
        var recibida = Request.Headers["X-Service-Key"].ToString();
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(esperada), Encoding.UTF8.GetBytes(recibida));
    }
}

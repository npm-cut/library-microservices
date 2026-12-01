using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Biblioteca.Notificaciones.Clients;
using Biblioteca.Notificaciones.Dtos;
using Biblioteca.Notificaciones.Models;
using Biblioteca.Notificaciones.Repositories;
using Biblioteca.Notificaciones.Security;

namespace Biblioteca.Notificaciones.Controllers;

/// <summary>Operaciones internas para otras APIs y el planificador (requieren X-Service-Key).</summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/internal/avisos")]
public class AvisosInternosController : ControllerBase
{
    private readonly IAvisoRepository _repo;
    private readonly IPrestamosClient _prestamos;
    private readonly IConfiguration _config;

    public AvisosInternosController(IAvisoRepository repo, IPrestamosClient prestamos, IConfiguration config)
    {
        _repo = repo;
        _prestamos = prestamos;
        _config = config;
    }

    /// <summary>Crea un aviso para un usuario (lo usan Multas y Reservas, RF-30).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(AvisoResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<AvisoResponse>> Crear([FromBody] CrearAvisoRequest request)
    {
        if (!ClaveInterna.EsValida(Request, _config))
            return Problem(statusCode: 401, title: "Clave de servicio inválida.");

        var aviso = new Aviso
        {
            UsuarioId = request.UsuarioId,
            Tipo = request.Tipo,
            Mensaje = request.Mensaje.Trim(),
            Leido = false,
            FechaCreacion = DateTime.UtcNow
        };
        await _repo.AgregarAsync(aviso);
        return Created($"/api/v1/avisos/{aviso.Id}", aviso.ToResponse());
    }

    /// <summary>Genera los avisos de préstamos próximos a vencer (planificador diario, RF-28).</summary>
    [HttpPost("generacion-vencimientos")]
    [ProducesResponseType(typeof(GeneracionVencimientosResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<GeneracionVencimientosResponse>> GenerarVencimientos(
        [FromQuery] int dias = 2, CancellationToken ct = default)
    {
        if (!ClaveInterna.EsValida(Request, _config))
            return Problem(statusCode: 401, title: "Clave de servicio inválida.");

        if (dias < 0 || dias > 14)
            return Problem(statusCode: 400, title: "Los días deben estar entre 0 y 14.");

        List<PrestamoPorVencerDto> porVencer;
        try
        {
            porVencer = await _prestamos.ListarPorVencerAsync(dias, ct);
        }
        catch (Exception ex) when (ex is HttpRequestException || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            return Problem(statusCode: 503, title: "Servicio no disponible.",
                detail: "La API de Préstamos no respondió en 3 segundos.");
        }

        var respuesta = new GeneracionVencimientosResponse();
        foreach (var p in porVencer)
        {
            var mensaje = $"Tu préstamo #{p.PrestamoId} vence el {p.FechaVencimiento:dd-MM-yyyy}. Devuélvelo a tiempo para evitar una suspensión.";
            if (await _repo.ExisteAsync(p.UsuarioId, "PorVencer", mensaje)) continue;

            await _repo.AgregarAsync(new Aviso
            {
                UsuarioId = p.UsuarioId,
                Tipo = "PorVencer",
                Mensaje = mensaje,
                Leido = false,
                FechaCreacion = DateTime.UtcNow
            });
            respuesta.AvisosCreados++;
        }
        return Ok(respuesta);
    }
}

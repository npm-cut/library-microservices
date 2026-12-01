using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Biblioteca.Reservas.Clients;
using Biblioteca.Reservas.Dtos;
using Biblioteca.Reservas.Models;
using Biblioteca.Reservas.Repositories;
using Biblioteca.Reservas.Security;

namespace Biblioteca.Reservas.Controllers;

/// <summary>Operaciones internas para otras APIs (requieren X-Service-Key).</summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/internal/reservas")]
public class ReservasInternasController : ControllerBase
{
    private readonly IReservaRepository _repo;
    private readonly INotificacionesClient _notificaciones;
    private readonly IConfiguration _config;

    public ReservasInternasController(IReservaRepository repo, INotificacionesClient notificaciones, IConfiguration config)
    {
        _repo = repo;
        _notificaciones = notificaciones;
        _config = config;
    }

    /// <summary>Activa la primera reserva pendiente de un libro devuelto (RF-21, RF-22).</summary>
    [HttpPost("libro/{libroId:int}/disponible")]
    [ProducesResponseType(typeof(ReservaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<ReservaResponse>> ActivarReservaDeLibro(int libroId, CancellationToken ct)
    {
        if (!ClaveInterna.EsValida(Request, _config))
            return Problem(statusCode: 401, title: "Clave de servicio inválida.");

        await _repo.ExpirarVencidasAsync();
        var reserva = await _repo.ObtenerPrimeraPendienteAsync(libroId);
        if (reserva is null) return NoContent();

        reserva.Estado = EstadoReserva.Disponible;
        reserva.FechaExpiracion = DateTime.UtcNow.AddHours(48);
        await _repo.ActualizarAsync(reserva);

        // Si Notificaciones no responde, la reserva igual queda activa.
        var hasta = reserva.FechaExpiracion.Value.ToLocalTime();
        var mensaje = $"Tu reserva del libro #{libroId} ya está disponible. Tienes 48 horas para retirarlo (hasta el {hasta:dd-MM-yyyy HH:mm}).";
        await _notificaciones.CrearAvisoAsync(reserva.UsuarioId, "ReservaDisponible", mensaje, ct);

        return Ok(reserva.ToResponse());
    }
}

using System.Security.Claims;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Biblioteca.Reservas.Clients;
using Biblioteca.Reservas.Dtos;
using Biblioteca.Reservas.Models;
using Biblioteca.Reservas.Repositories;

namespace Biblioteca.Reservas.Controllers;

/// <summary>Reservas de libros sin stock.</summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class ReservasController : ControllerBase
{
    private readonly IReservaRepository _repo;
    private readonly ICatalogoClient _catalogo;

    public ReservasController(IReservaRepository repo, ICatalogoClient catalogo)
    {
        _repo = repo;
        _catalogo = catalogo;
    }

    private int? UsuarioActual()
    {
        var valor = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue("sub")
                    ?? User.FindFirstValue("id");
        return int.TryParse(valor, out var id) ? id : null;
    }

    private static void AjustarPagina(ref int page, ref int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 1;
        if (pageSize > 100) pageSize = 100;
    }

    /// <summary>El Lector reserva un libro que no tiene stock (RF-20, RF-23).</summary>
    [HttpPost]
    [Authorize(Roles = "Lector")]
    [ProducesResponseType(typeof(ReservaResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<ReservaResponse>> Crear([FromBody] ReservaRequest request, CancellationToken ct)
    {
        var usuarioId = UsuarioActual();
        if (usuarioId is null) return Unauthorized();

        LibroInfo? libro;
        try
        {
            libro = await _catalogo.ObtenerLibroAsync(request.LibroId, Request.Headers.Authorization.ToString(), ct);
        }
        catch (Exception ex) when (ex is HttpRequestException || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            return Problem(statusCode: 503, title: "Servicio no disponible.",
                detail: "La API de Catálogo no respondió en 3 segundos.");
        }

        if (libro is null) return Problem(statusCode: 404, title: "El libro no existe.");
        if (libro.Stock > 0)
            return Problem(statusCode: 409, title: "El libro todavía tiene stock.",
                detail: "Pídelo en préstamo en lugar de reservarlo.");

        await _repo.ExpirarVencidasAsync();
        if (await _repo.ExisteActivaAsync(usuarioId.Value, request.LibroId))
            return Problem(statusCode: 409, title: "Ya tienes una reserva activa de este libro.");

        var reserva = new Reserva
        {
            UsuarioId = usuarioId.Value,
            LibroId = request.LibroId,
            FechaReserva = DateTime.UtcNow,
            Estado = EstadoReserva.Pendiente
        };
        await _repo.AgregarAsync(reserva);
        return Created($"/api/v1/reservas/{reserva.Id}", reserva.ToResponse());
    }

    /// <summary>Lista todas las reservas (Administrador).</summary>
    [HttpGet]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(List<ReservaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReservaResponse>>> Listar(
        [FromQuery] string? estado, [FromQuery] int? libroId, [FromQuery] int? usuarioId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (!string.IsNullOrWhiteSpace(estado) && !EstadoReserva.Todos.Contains(estado))
            return Problem(statusCode: 400, title: "Estado inválido.",
                detail: "Usa Pendiente, Disponible, Retirada, Cancelada o Expirada.");

        AjustarPagina(ref page, ref pageSize);
        await _repo.ExpirarVencidasAsync();
        var (items, total) = await _repo.ListarAsync(estado, libroId, usuarioId, page, pageSize);
        Response.Headers["X-Total-Count"] = total.ToString();
        return Ok(items.Select(r => r.ToResponse()).ToList());
    }

    /// <summary>Lista las reservas del Lector autenticado.</summary>
    [HttpGet("mis")]
    [Authorize(Roles = "Lector")]
    [ProducesResponseType(typeof(List<ReservaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReservaResponse>>> ListarMis(
        [FromQuery] string? estado, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var usuarioId = UsuarioActual();
        if (usuarioId is null) return Unauthorized();

        if (!string.IsNullOrWhiteSpace(estado) && !EstadoReserva.Todos.Contains(estado))
            return Problem(statusCode: 400, title: "Estado inválido.",
                detail: "Usa Pendiente, Disponible, Retirada, Cancelada o Expirada.");

        AjustarPagina(ref page, ref pageSize);
        await _repo.ExpirarVencidasAsync();
        var (items, total) = await _repo.ListarAsync(estado, null, usuarioId, page, pageSize);
        Response.Headers["X-Total-Count"] = total.ToString();
        return Ok(items.Select(r => r.ToResponse()).ToList());
    }

    /// <summary>Obtiene una reserva. Un Lector solo ve las suyas.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ReservaResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReservaResponse>> Obtener(int id)
    {
        var usuarioId = UsuarioActual();
        if (usuarioId is null) return Unauthorized();

        await _repo.ExpirarVencidasAsync();
        var reserva = await _repo.ObtenerAsync(id);
        if (reserva is null) return Problem(statusCode: 404, title: "Reserva no encontrada.");
        if (!User.IsInRole("Administrador") && reserva.UsuarioId != usuarioId)
            return Problem(statusCode: 403, title: "Esta reserva pertenece a otro usuario.");
        return Ok(reserva.ToResponse());
    }

    /// <summary>Cancela una reserva (su dueño o un Administrador).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Cancelar(int id)
    {
        var usuarioId = UsuarioActual();
        if (usuarioId is null) return Unauthorized();

        await _repo.ExpirarVencidasAsync();
        var reserva = await _repo.ObtenerAsync(id);
        if (reserva is null) return Problem(statusCode: 404, title: "Reserva no encontrada.");
        if (!User.IsInRole("Administrador") && reserva.UsuarioId != usuarioId)
            return Problem(statusCode: 403, title: "Esta reserva pertenece a otro usuario.");
        if (reserva.Estado != EstadoReserva.Pendiente && reserva.Estado != EstadoReserva.Disponible)
            return Problem(statusCode: 409, title: "La reserva ya no se puede cancelar.",
                detail: $"Su estado actual es {reserva.Estado}.");

        reserva.Estado = EstadoReserva.Cancelada;
        await _repo.ActualizarAsync(reserva);
        return NoContent();
    }

    /// <summary>El Administrador registra el retiro de una reserva Disponible.</summary>
    [HttpPost("{id:int}/retiro")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(ReservaResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReservaResponse>> RegistrarRetiro(int id)
    {
        await _repo.ExpirarVencidasAsync();
        var reserva = await _repo.ObtenerAsync(id);
        if (reserva is null) return Problem(statusCode: 404, title: "Reserva no encontrada.");
        if (reserva.Estado != EstadoReserva.Disponible)
            return Problem(statusCode: 409, title: "La reserva no está Disponible.",
                detail: $"Su estado actual es {reserva.Estado}.");

        reserva.Estado = EstadoReserva.Retirada;
        await _repo.ActualizarAsync(reserva);
        return Ok(reserva.ToResponse());
    }
}

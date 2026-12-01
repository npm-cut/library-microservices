using System.ComponentModel.DataAnnotations;
using Biblioteca.Reservas.Models;

namespace Biblioteca.Reservas.Dtos;

public class ReservaRequest
{
    [Range(1, int.MaxValue)]
    public int LibroId { get; set; }
}

public class ReservaResponse
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int LibroId { get; set; }
    public DateTime FechaReserva { get; set; }
    public DateTime? FechaExpiracion { get; set; }
    public string Estado { get; set; } = string.Empty;
}

public static class ReservaMapeo
{
    public static ReservaResponse ToResponse(this Reserva r) => new()
    {
        Id = r.Id,
        UsuarioId = r.UsuarioId,
        LibroId = r.LibroId,
        FechaReserva = r.FechaReserva,
        FechaExpiracion = r.FechaExpiracion,
        Estado = r.Estado
    };
}

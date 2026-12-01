using Biblioteca.Reservas.Models;

namespace Biblioteca.Reservas.Repositories;

public interface IReservaRepository
{
    Task ExpirarVencidasAsync();
    Task<(List<Reserva> Items, int Total)> ListarAsync(string? estado, int? libroId, int? usuarioId, int page, int pageSize);
    Task<Reserva?> ObtenerAsync(int id);
    Task<bool> ExisteActivaAsync(int usuarioId, int libroId);
    Task<Reserva?> ObtenerPrimeraPendienteAsync(int libroId);
    Task AgregarAsync(Reserva reserva);
    Task ActualizarAsync(Reserva reserva);
}

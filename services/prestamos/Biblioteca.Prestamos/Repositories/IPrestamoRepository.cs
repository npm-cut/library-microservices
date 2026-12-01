using Biblioteca.Prestamos.Models;

namespace Biblioteca.Prestamos.Repositories;

public interface IPrestamoRepository
{
    Task<Prestamo?> ObtenerPorIdAsync(int id);
    Task<(List<Prestamo> Items, int Total)> ListarAsync(string? estado, int? usuarioId, bool soloVencidos, DateOnly hoy, int page, int pageSize);
    Task<int> ContarActivosAsync(int usuarioId);
    Task<bool> TieneVencidosAsync(int usuarioId, DateOnly hoy);
    Task<List<Prestamo>> ListarPorVencerAsync(DateOnly hoy, int dias);
    Task AgregarAsync(Prestamo prestamo);
    Task ActualizarAsync(Prestamo prestamo);
}

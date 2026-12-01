using Microsoft.EntityFrameworkCore;
using Biblioteca.Reservas.Models;

namespace Biblioteca.Reservas.Repositories;

public class ReservaRepository : IReservaRepository
{
    private readonly BibliotecaDbContext _db;

    public ReservaRepository(BibliotecaDbContext db) => _db = db;

    // Las reservas Disponibles que pasaron las 48 horas se marcan como Expiradas.
    public async Task ExpirarVencidasAsync()
    {
        var ahora = DateTime.UtcNow;
        await _db.Reservas
            .Where(r => r.Estado == EstadoReserva.Disponible && r.FechaExpiracion != null && r.FechaExpiracion < ahora)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.Estado, EstadoReserva.Expirada));
    }

    public async Task<(List<Reserva> Items, int Total)> ListarAsync(string? estado, int? libroId, int? usuarioId, int page, int pageSize)
    {
        var consulta = _db.Reservas.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(estado)) consulta = consulta.Where(r => r.Estado == estado);
        if (libroId.HasValue) consulta = consulta.Where(r => r.LibroId == libroId.Value);
        if (usuarioId.HasValue) consulta = consulta.Where(r => r.UsuarioId == usuarioId.Value);

        var total = await consulta.CountAsync();
        var items = await consulta
            .OrderByDescending(r => r.FechaReserva)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return (items, total);
    }

    public Task<Reserva?> ObtenerAsync(int id) => _db.Reservas.FirstOrDefaultAsync(r => r.Id == id);

    public Task<bool> ExisteActivaAsync(int usuarioId, int libroId) =>
        _db.Reservas.AnyAsync(r => r.UsuarioId == usuarioId && r.LibroId == libroId
            && (r.Estado == EstadoReserva.Pendiente || r.Estado == EstadoReserva.Disponible));

    public Task<Reserva?> ObtenerPrimeraPendienteAsync(int libroId) =>
        _db.Reservas
            .Where(r => r.LibroId == libroId && r.Estado == EstadoReserva.Pendiente)
            .OrderBy(r => r.FechaReserva).ThenBy(r => r.Id)
            .FirstOrDefaultAsync();

    public async Task AgregarAsync(Reserva reserva)
    {
        _db.Reservas.Add(reserva);
        await _db.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Reserva reserva)
    {
        _db.Reservas.Update(reserva);
        await _db.SaveChangesAsync();
    }
}

using Microsoft.EntityFrameworkCore;
using Biblioteca.Prestamos.Models;

namespace Biblioteca.Prestamos.Repositories;

public class PrestamoRepository : IPrestamoRepository
{
    private readonly BibliotecaDbContext _context;

    public PrestamoRepository(BibliotecaDbContext context)
    {
        _context = context;
    }

    public Task<Prestamo?> ObtenerPorIdAsync(int id) =>
        _context.Prestamos.FirstOrDefaultAsync(p => p.Id == id);

    public async Task<(List<Prestamo> Items, int Total)> ListarAsync(
        string? estado, int? usuarioId, bool soloVencidos, DateOnly hoy, int page, int pageSize)
    {
        var consulta = _context.Prestamos.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(estado))
            consulta = consulta.Where(p => p.Estado == estado);
        if (usuarioId.HasValue)
            consulta = consulta.Where(p => p.UsuarioId == usuarioId.Value);
        if (soloVencidos)
            consulta = consulta.Where(p => p.Estado == "Activo" && p.FechaVencimiento < hoy);

        consulta = consulta.OrderByDescending(p => p.Id);

        var total = await consulta.CountAsync();
        var items = await consulta.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public Task<int> ContarActivosAsync(int usuarioId) =>
        _context.Prestamos.CountAsync(p => p.UsuarioId == usuarioId && p.Estado == "Activo");

    public Task<bool> TieneVencidosAsync(int usuarioId, DateOnly hoy) =>
        _context.Prestamos.AnyAsync(p =>
            p.UsuarioId == usuarioId && p.Estado == "Activo" && p.FechaVencimiento < hoy);

    public Task<List<Prestamo>> ListarPorVencerAsync(DateOnly hoy, int dias)
    {
        var limite = hoy.AddDays(dias);
        return _context.Prestamos.AsNoTracking()
            .Where(p => p.Estado == "Activo" && p.FechaVencimiento >= hoy && p.FechaVencimiento <= limite)
            .OrderBy(p => p.FechaVencimiento)
            .ToListAsync();
    }

    public async Task AgregarAsync(Prestamo prestamo)
    {
        _context.Prestamos.Add(prestamo);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Prestamo prestamo)
    {
        _context.Prestamos.Update(prestamo);
        await _context.SaveChangesAsync();
    }
}

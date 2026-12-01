using Microsoft.EntityFrameworkCore;
using Biblioteca.Multas.Models;

namespace Biblioteca.Multas.Repositories;

public class MultaRepository : IMultaRepository
{
    private readonly BibliotecaDbContext _context;

    public MultaRepository(BibliotecaDbContext context)
    {
        _context = context;
    }

    public Task<Multa?> ObtenerPorIdAsync(int id) =>
        _context.Multas.FirstOrDefaultAsync(m => m.Id == id);

    public Task<Multa?> ObtenerPorPrestamoAsync(int prestamoId) =>
        _context.Multas.AsNoTracking().FirstOrDefaultAsync(m => m.PrestamoId == prestamoId);

    public async Task<(List<Multa> Items, int Total)> ListarAsync(string? estado, int? usuarioId, int page, int pageSize)
    {
        var consulta = _context.Multas.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(estado))
            consulta = consulta.Where(m => m.Estado == estado);
        if (usuarioId.HasValue)
            consulta = consulta.Where(m => m.UsuarioId == usuarioId.Value);

        consulta = consulta.OrderByDescending(m => m.Id);

        var total = await consulta.CountAsync();
        var items = await consulta.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<(int Cantidad, decimal Monto)> ResumenPendientesAsync(int usuarioId)
    {
        var pendientes = _context.Multas.Where(m => m.UsuarioId == usuarioId && m.Estado == "Pendiente");
        var cantidad = await pendientes.CountAsync();
        var monto = cantidad == 0 ? 0m : await pendientes.SumAsync(m => m.Monto);
        return (cantidad, monto);
    }

    public async Task AgregarAsync(Multa multa)
    {
        _context.Multas.Add(multa);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Multa multa)
    {
        _context.Multas.Update(multa);
        await _context.SaveChangesAsync();
    }

    public async Task<ConfiguracionMulta> ObtenerConfiguracionAsync()
    {
        var configuracion = await _context.ConfiguracionMultas.FirstOrDefaultAsync();
        if (configuracion is null)
        {
            configuracion = new ConfiguracionMulta { MultaActiva = false, MontoDiario = 500m };
            _context.ConfiguracionMultas.Add(configuracion);
            await _context.SaveChangesAsync();
        }
        return configuracion;
    }

    public async Task GuardarConfiguracionAsync(ConfiguracionMulta configuracion)
    {
        _context.ConfiguracionMultas.Update(configuracion);
        await _context.SaveChangesAsync();
    }
}

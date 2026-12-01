using Microsoft.EntityFrameworkCore;
using Biblioteca.Notificaciones.Models;

namespace Biblioteca.Notificaciones.Repositories;

public class AvisoRepository : IAvisoRepository
{
    private readonly BibliotecaDbContext _db;

    public AvisoRepository(BibliotecaDbContext db) => _db = db;

    public async Task<(List<Aviso> Items, int Total)> ListarPorUsuarioAsync(int usuarioId, bool soloNoLeidos, int page, int pageSize)
    {
        var consulta = _db.Avisos.AsNoTracking().Where(a => a.UsuarioId == usuarioId);
        if (soloNoLeidos) consulta = consulta.Where(a => !a.Leido);

        var total = await consulta.CountAsync();
        var items = await consulta
            .OrderByDescending(a => a.FechaCreacion)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return (items, total);
    }

    public Task<Aviso?> ObtenerAsync(int id) => _db.Avisos.FirstOrDefaultAsync(a => a.Id == id);

    public Task<bool> ExisteAsync(int usuarioId, string tipo, string mensaje) =>
        _db.Avisos.AnyAsync(a => a.UsuarioId == usuarioId && a.Tipo == tipo && a.Mensaje == mensaje);

    public async Task AgregarAsync(Aviso aviso)
    {
        _db.Avisos.Add(aviso);
        await _db.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Aviso aviso)
    {
        _db.Avisos.Update(aviso);
        await _db.SaveChangesAsync();
    }

    public async Task EliminarAsync(Aviso aviso)
    {
        _db.Avisos.Remove(aviso);
        await _db.SaveChangesAsync();
    }
}

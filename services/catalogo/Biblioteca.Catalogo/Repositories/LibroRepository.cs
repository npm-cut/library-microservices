using Microsoft.EntityFrameworkCore;
using Biblioteca.Catalogo.Models;

namespace Biblioteca.Catalogo.Repositories;

public class LibroRepository : ILibroRepository
{
    private readonly BibliotecaDbContext _context;

    public LibroRepository(BibliotecaDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Libro>> GetAllAsync()
    {
        return await _context.Libros.AsNoTracking().ToListAsync();
    }

    public async Task<Libro?> GetByIdAsync(int id)
    {
        return await _context.Libros.FindAsync(id);
    }

    public async Task<Libro> AddAsync(Libro libro)
    {
        _context.Libros.Add(libro);
        await _context.SaveChangesAsync();
        return libro;
    }

    public async Task<bool> UpdateAsync(Libro libro)
    {
        if (!await ExistsAsync(libro.Id))
            return false;

        _context.Entry(libro).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var libro = await _context.Libros.FindAsync(id);
        if (libro == null)
            return false;

        _context.Libros.Remove(libro);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Libros.AnyAsync(l => l.Id == id);
    }
    public async Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null)
    {
        return await _context.Libros.AnyAsync(l => l.Isbn == isbn && (excludeId == null || l.Id != excludeId));
    }
    public async Task<bool> AutorExistsAsync(int id)
    {
        return await _context.Autores.AnyAsync(a => a.Id == id);
    }
    public async Task<bool> CategoriaExistsAsync(int id)
    {
        return await _context.Categorias.AnyAsync(c => c.Id == id);
    }
}
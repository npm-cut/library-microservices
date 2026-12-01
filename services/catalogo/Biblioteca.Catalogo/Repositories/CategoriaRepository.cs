using Microsoft.EntityFrameworkCore;
using Biblioteca.Catalogo.Models;

namespace Biblioteca.Catalogo.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly BibliotecaDbContext _context;

        public CategoriaRepository(BibliotecaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Categoria>> GetAllAsync()
        {
            return await _context.Categorias.AsNoTracking().ToListAsync();
        }

        public async Task<Categoria?> GetByIdAsync(int id)
        {
            return await _context.Categorias.FindAsync(id);
        }

        public async Task<Categoria> AddAsync(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }

        public async Task UpdateAsync(Categoria categoria)
        {
            _context.Entry(categoria).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null)
                return false;

            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> NombreExistsAsync(string nombre, int? excludeId = null)
        {
            return await _context.Categorias
                .AnyAsync(c => c.Nombre == nombre && (excludeId == null || c.Id != excludeId));
        }

        public async Task<bool> TieneLibrosAsync(int id)
        {
            return await _context.Libros.AnyAsync(l => l.CategoriaId == id);
        }
    }
}
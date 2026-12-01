using Microsoft.EntityFrameworkCore;
using Biblioteca.Catalogo.Models;

namespace Biblioteca.Catalogo.Repositories
{
    public class AutorRepository : IAutorRepository
    {
        private readonly BibliotecaDbContext _context;

        public AutorRepository(BibliotecaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Autore>> GetAllAsync()
        {
            return await _context.Autores.AsNoTracking().ToListAsync();
        }

        public async Task<Autore?> GetByIdAsync(int id)
        {
            return await _context.Autores.FindAsync(id);
        }

        public async Task<Autore> AddAsync(Autore autor)
        {
            _context.Autores.Add(autor);
            await _context.SaveChangesAsync();
            return autor;
        }

        public async Task UpdateAsync(Autore autor)
        {
            _context.Entry(autor).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var autor = await _context.Autores.FindAsync(id);
            if (autor == null)
                return false;

            _context.Autores.Remove(autor);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TieneLibrosAsync(int id)
        {
            return await _context.Libros.AnyAsync(l => l.AutorId == id);
        }
    }
}
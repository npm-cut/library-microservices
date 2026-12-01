using Biblioteca.Catalogo.Models;
namespace Biblioteca.Catalogo.Repositories
{
    public interface ILibroRepository
    {
        Task<IEnumerable<Libro>> GetAllAsync();
        Task<Libro?> GetByIdAsync(int id);
        Task<Libro> AddAsync(Libro libro);
        Task<bool> UpdateAsync(Libro libro);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null);
        Task<bool> AutorExistsAsync(int id);
        Task<bool> CategoriaExistsAsync(int id);
    }
}

using Biblioteca.Catalogo.Models;

namespace Biblioteca.Catalogo.Repositories
{
    public interface IAutorRepository
    {
        Task<IEnumerable<Autore>> GetAllAsync();
        Task<Autore?> GetByIdAsync(int id);
        Task<Autore> AddAsync(Autore autor);
        Task UpdateAsync(Autore autor);
        Task<bool> DeleteAsync(int id);
        Task<bool> TieneLibrosAsync(int id);
    }
}
using Biblioteca.Identidad.Models;

namespace Biblioteca.Identidad.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task<Role?> GetRoleByNameAsync(string nombre);
        Task AddAsync(Usuario usuario);
        Task<IEnumerable<Usuario>> GetAllAsync();
        Task<Role?> GetRoleByIdAsync(int id);
        Task<Usuario?> GetByIdAsync(int id);
        Task<int> CountByRoleAsync(int rolId);
        Task RemoveAsync(Usuario usuario);
    }
}
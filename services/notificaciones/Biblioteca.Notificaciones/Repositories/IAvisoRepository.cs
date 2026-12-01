using Biblioteca.Notificaciones.Models;

namespace Biblioteca.Notificaciones.Repositories;

public interface IAvisoRepository
{
    Task<(List<Aviso> Items, int Total)> ListarPorUsuarioAsync(int usuarioId, bool soloNoLeidos, int page, int pageSize);
    Task<Aviso?> ObtenerAsync(int id);
    Task<bool> ExisteAsync(int usuarioId, string tipo, string mensaje);
    Task AgregarAsync(Aviso aviso);
    Task ActualizarAsync(Aviso aviso);
    Task EliminarAsync(Aviso aviso);
}

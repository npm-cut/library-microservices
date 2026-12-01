using Biblioteca.Multas.Models;

namespace Biblioteca.Multas.Repositories;

public interface IMultaRepository
{
    Task<Multa?> ObtenerPorIdAsync(int id);
    Task<Multa?> ObtenerPorPrestamoAsync(int prestamoId);
    Task<(List<Multa> Items, int Total)> ListarAsync(string? estado, int? usuarioId, int page, int pageSize);
    Task<(int Cantidad, decimal Monto)> ResumenPendientesAsync(int usuarioId);
    Task AgregarAsync(Multa multa);
    Task ActualizarAsync(Multa multa);
    Task<ConfiguracionMulta> ObtenerConfiguracionAsync();
    Task GuardarConfiguracionAsync(ConfiguracionMulta configuracion);
}

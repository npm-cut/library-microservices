using System.Net.Http.Json;

namespace Biblioteca.Notificaciones.Clients;

public class PrestamoPorVencerDto
{
    public int PrestamoId { get; set; }
    public int UsuarioId { get; set; }
    public int LibroId { get; set; }
    public DateOnly FechaVencimiento { get; set; }
    public int DiasRestantes { get; set; }
}

public interface IPrestamosClient
{
    Task<List<PrestamoPorVencerDto>> ListarPorVencerAsync(int dias, CancellationToken ct);
}

public class PrestamosClient : IPrestamosClient
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;

    public PrestamosClient(HttpClient http, IConfiguration config)
    {
        _http = http;
        _config = config;
    }

    public async Task<List<PrestamoPorVencerDto>> ListarPorVencerAsync(int dias, CancellationToken ct)
    {
        using var peticion = new HttpRequestMessage(HttpMethod.Get, $"api/v1/internal/prestamos/por-vencer?dias={dias}");
        peticion.Headers.Add("X-Service-Key", _config["Services:Key"] ?? string.Empty);

        using var respuesta = await _http.SendAsync(peticion, ct);
        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<List<PrestamoPorVencerDto>>(cancellationToken: ct)
               ?? new List<PrestamoPorVencerDto>();
    }
}

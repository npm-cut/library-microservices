using System.Net.Http.Json;

namespace Biblioteca.Reservas.Clients;

public interface INotificacionesClient
{
    /// <summary>Crea un aviso. Devuelve false si Notificaciones no respondió (no corta el flujo).</summary>
    Task<bool> CrearAvisoAsync(int usuarioId, string tipo, string mensaje, CancellationToken ct);
}

public class NotificacionesClient : INotificacionesClient
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;

    public NotificacionesClient(HttpClient http, IConfiguration config)
    {
        _http = http;
        _config = config;
    }

    public async Task<bool> CrearAvisoAsync(int usuarioId, string tipo, string mensaje, CancellationToken ct)
    {
        try
        {
            using var peticion = new HttpRequestMessage(HttpMethod.Post, "api/v1/internal/avisos")
            {
                Content = JsonContent.Create(new { usuarioId, tipo, mensaje })
            };
            peticion.Headers.Add("X-Service-Key", _config["Services:Key"] ?? string.Empty);

            using var respuesta = await _http.SendAsync(peticion, ct);
            return respuesta.IsSuccessStatusCode;
        }
        catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
        {
            return false;
        }
    }
}

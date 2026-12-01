using System.Security.Cryptography;
using System.Text;

namespace Biblioteca.Multas.Clients;

// Comprueba la cabecera X-Service-Key de las llamadas internas entre APIs
public static class ClaveInterna
{
    public static bool EsValida(HttpRequest solicitud, IConfiguration config)
    {
        var esperada = config["Services:Key"];
        if (string.IsNullOrEmpty(esperada)) return false;
        var recibida = solicitud.Headers["X-Service-Key"].ToString();
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(esperada), Encoding.UTF8.GetBytes(recibida));
    }
}

public interface INotificacionesClient
{
    // true si el aviso se creo; false si Notificaciones no respondio o lo rechazo
    Task<bool> EnviarAvisoAsync(int usuarioId, string tipo, string mensaje);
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

    public async Task<bool> EnviarAvisoAsync(int usuarioId, string tipo, string mensaje)
    {
        try
        {
            var clave = _config["Services:Key"]
                ?? throw new InvalidOperationException("Falta la variable Services__Key");
            using var solicitud = new HttpRequestMessage(HttpMethod.Post, "api/v1/internal/avisos");
            solicitud.Headers.Add("X-Service-Key", clave);
            solicitud.Content = System.Net.Http.Json.JsonContent.Create(new { usuarioId, tipo, mensaje });
            using var respuesta = await _http.SendAsync(solicitud);
            return respuesta.IsSuccessStatusCode;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return false;
        }
    }
}

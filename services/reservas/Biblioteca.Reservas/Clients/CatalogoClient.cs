using System.Net;
using System.Net.Http.Json;

namespace Biblioteca.Reservas.Clients;

public class LibroInfo
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public int Stock { get; set; }
}

public interface ICatalogoClient
{
    /// <summary>Consulta el libro en Catálogo con el token del Lector. Devuelve null si no existe.</summary>
    Task<LibroInfo?> ObtenerLibroAsync(int libroId, string authorization, CancellationToken ct);
}

public class CatalogoClient : ICatalogoClient
{
    private readonly HttpClient _http;

    public CatalogoClient(HttpClient http) => _http = http;

    public async Task<LibroInfo?> ObtenerLibroAsync(int libroId, string authorization, CancellationToken ct)
    {
        using var peticion = new HttpRequestMessage(HttpMethod.Get, $"api/v1/libros/{libroId}");
        if (!string.IsNullOrWhiteSpace(authorization))
            peticion.Headers.TryAddWithoutValidation("Authorization", authorization);

        using var respuesta = await _http.SendAsync(peticion, ct);
        if (respuesta.StatusCode == HttpStatusCode.NotFound) return null;
        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<LibroInfo>(cancellationToken: ct);
    }
}

using System.Net;
using System.Net.Http.Json;

namespace Biblioteca.Prestamos.Clients;

public enum ResultadoStock { Ok, SinStock, NoEncontrado, NoDisponible }

public interface ICatalogoClient
{
    Task<ResultadoStock> DescontarStockAsync(int libroId);
    Task<bool> ReponerStockAsync(int libroId);
}

public interface IMultasClient
{
    // true/false si respondio, null si Multas no respondio
    Task<bool?> TienePendientesAsync(int usuarioId);
    Task<bool?> CrearMultaAsync(int prestamoId, int usuarioId, int diasAtraso);
}

public interface IReservasClient
{
    // true si activo una reserva, false si no habia, null si Reservas no respondio
    Task<bool?> ActivarSiguienteAsync(int libroId);
}

internal static class LlamadaInterna
{
    public static HttpRequestMessage Crear(HttpMethod metodo, string ruta, IConfiguration config, object? cuerpo = null)
    {
        var clave = config["Services:Key"]
            ?? throw new InvalidOperationException("Falta la variable Services__Key");
        var solicitud = new HttpRequestMessage(metodo, ruta);
        solicitud.Headers.Add("X-Service-Key", clave);
        if (cuerpo is not null)
            solicitud.Content = JsonContent.Create(cuerpo);
        return solicitud;
    }

    // La otra API esta caida o no respondio dentro del tiempo de espera
    public static bool NoRespondio(Exception ex) => ex is HttpRequestException or TaskCanceledException;
}

public class CatalogoClient : ICatalogoClient
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;

    public CatalogoClient(HttpClient http, IConfiguration config)
    {
        _http = http;
        _config = config;
    }

    public async Task<ResultadoStock> DescontarStockAsync(int libroId)
    {
        try
        {
            using var solicitud = LlamadaInterna.Crear(HttpMethod.Post,
                $"api/v1/internal/libros/{libroId}/stock/descuento", _config, new { cantidad = 1 });
            using var respuesta = await _http.SendAsync(solicitud);
            return respuesta.StatusCode switch
            {
                HttpStatusCode.OK => ResultadoStock.Ok,
                HttpStatusCode.Conflict => ResultadoStock.SinStock,
                HttpStatusCode.NotFound => ResultadoStock.NoEncontrado,
                _ => ResultadoStock.NoDisponible
            };
        }
        catch (Exception ex) when (LlamadaInterna.NoRespondio(ex))
        {
            return ResultadoStock.NoDisponible;
        }
    }

    public async Task<bool> ReponerStockAsync(int libroId)
    {
        try
        {
            using var solicitud = LlamadaInterna.Crear(HttpMethod.Post,
                $"api/v1/internal/libros/{libroId}/stock/reposicion", _config, new { cantidad = 1 });
            using var respuesta = await _http.SendAsync(solicitud);
            return respuesta.IsSuccessStatusCode;
        }
        catch (Exception ex) when (LlamadaInterna.NoRespondio(ex))
        {
            return false;
        }
    }
}

public class MultasClient : IMultasClient
{
    private record MultasPendientes(bool TienePendientes);

    private readonly HttpClient _http;
    private readonly IConfiguration _config;

    public MultasClient(HttpClient http, IConfiguration config)
    {
        _http = http;
        _config = config;
    }

    public async Task<bool?> TienePendientesAsync(int usuarioId)
    {
        try
        {
            using var solicitud = LlamadaInterna.Crear(HttpMethod.Get,
                $"api/v1/internal/multas/usuarios/{usuarioId}/pendientes", _config);
            using var respuesta = await _http.SendAsync(solicitud);
            if (!respuesta.IsSuccessStatusCode) return null;
            var datos = await respuesta.Content.ReadFromJsonAsync<MultasPendientes>();
            return datos?.TienePendientes ?? false;
        }
        catch (Exception ex) when (LlamadaInterna.NoRespondio(ex))
        {
            return null;
        }
    }

    public async Task<bool?> CrearMultaAsync(int prestamoId, int usuarioId, int diasAtraso)
    {
        try
        {
            using var solicitud = LlamadaInterna.Crear(HttpMethod.Post, "api/v1/internal/multas", _config,
                new { prestamoId, usuarioId, diasAtraso });
            using var respuesta = await _http.SendAsync(solicitud);
            return respuesta.StatusCode switch
            {
                HttpStatusCode.Created => true,
                HttpStatusCode.NoContent => false,
                HttpStatusCode.Conflict => false,
                _ => null
            };
        }
        catch (Exception ex) when (LlamadaInterna.NoRespondio(ex))
        {
            return null;
        }
    }
}

public class ReservasClient : IReservasClient
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;

    public ReservasClient(HttpClient http, IConfiguration config)
    {
        _http = http;
        _config = config;
    }

    public async Task<bool?> ActivarSiguienteAsync(int libroId)
    {
        try
        {
            using var solicitud = LlamadaInterna.Crear(HttpMethod.Post,
                $"api/v1/internal/reservas/libro/{libroId}/disponible", _config);
            using var respuesta = await _http.SendAsync(solicitud);
            return respuesta.StatusCode switch
            {
                HttpStatusCode.OK => true,
                HttpStatusCode.NoContent => false,
                HttpStatusCode.NotFound => false,
                _ => null
            };
        }
        catch (Exception ex) when (LlamadaInterna.NoRespondio(ex))
        {
            return null;
        }
    }
}

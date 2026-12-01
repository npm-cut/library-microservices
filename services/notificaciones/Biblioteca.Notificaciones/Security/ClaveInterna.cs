using System.Security.Cryptography;
using System.Text;

namespace Biblioteca.Notificaciones.Security;

public static class ClaveInterna
{
    public static bool EsValida(HttpRequest request, IConfiguration config)
    {
        var esperada = config["Services:Key"];
        if (string.IsNullOrWhiteSpace(esperada)) return false;
        if (!request.Headers.TryGetValue("X-Service-Key", out var recibida)) return false;

        var a = Encoding.UTF8.GetBytes(esperada);
        var b = Encoding.UTF8.GetBytes(recibida.ToString());
        return a.Length == b.Length && CryptographicOperations.FixedTimeEquals(a, b);
    }
}

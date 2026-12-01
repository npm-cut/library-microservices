using System.Security.Cryptography;
using System.Text;

namespace Biblioteca.Catalogo.Security;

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

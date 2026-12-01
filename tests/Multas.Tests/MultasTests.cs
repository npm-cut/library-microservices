using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using Biblioteca.Multas.Clients;
using Biblioteca.Multas.Controllers;
using Biblioteca.Multas.Dtos;
using Biblioteca.Multas.Models;
using Biblioteca.Multas.Repositories;
using Xunit;

namespace Multas.Tests;

// ---------- Piezas falsas para probar sin base de datos ni otras APIs ----------

public class RepoMultasFalso : IMultaRepository
{
    public List<Multa> Datos { get; } = new();
    public ConfiguracionMulta Configuracion { get; } = new() { Id = 1, MultaActiva = false, MontoDiario = 500 };
    private int _siguienteId = 1;

    public Task<Multa?> ObtenerPorIdAsync(int id) => Task.FromResult(Datos.FirstOrDefault(m => m.Id == id));

    public Task<Multa?> ObtenerPorPrestamoAsync(int prestamoId) =>
        Task.FromResult(Datos.FirstOrDefault(m => m.PrestamoId == prestamoId));

    public Task<(List<Multa> Items, int Total)> ListarAsync(string? estado, int? usuarioId, int page, int pageSize)
    {
        var filtradas = Datos
            .Where(m => (estado is null || m.Estado == estado) && (usuarioId is null || m.UsuarioId == usuarioId))
            .ToList();
        return Task.FromResult((Items: filtradas, Total: filtradas.Count));
    }

    public Task<(int Cantidad, decimal Monto)> ResumenPendientesAsync(int usuarioId)
    {
        var pendientes = Datos.Where(m => m.UsuarioId == usuarioId && m.Estado == "Pendiente").ToList();
        return Task.FromResult((Cantidad: pendientes.Count, Monto: pendientes.Sum(m => m.Monto)));
    }

    public Task AgregarAsync(Multa multa)
    {
        multa.Id = _siguienteId++;
        Datos.Add(multa);
        return Task.CompletedTask;
    }

    public Task ActualizarAsync(Multa multa) => Task.CompletedTask;

    public Task<ConfiguracionMulta> ObtenerConfiguracionAsync() => Task.FromResult(Configuracion);

    public Task GuardarConfiguracionAsync(ConfiguracionMulta configuracion) => Task.CompletedTask;
}

public class NotificacionesFalso : INotificacionesClient
{
    public bool Responde { get; set; } = true;
    public List<(int UsuarioId, string Tipo, string Mensaje)> Avisos { get; } = new();

    public Task<bool> EnviarAvisoAsync(int usuarioId, string tipo, string mensaje)
    {
        Avisos.Add((usuarioId, tipo, mensaje));
        return Task.FromResult(Responde);
    }
}

// Permite usar Problem(...) dentro de un controlador sin levantar toda la aplicación.
public class FabricaProblemas : ProblemDetailsFactory
{
    public override ProblemDetails CreateProblemDetails(HttpContext httpContext, int? statusCode = null,
        string? title = null, string? type = null, string? detail = null, string? instance = null) =>
        new() { Status = statusCode ?? 500, Title = title, Type = type, Detail = detail, Instance = instance };

    public override ValidationProblemDetails CreateValidationProblemDetails(HttpContext httpContext,
        ModelStateDictionary modelStateDictionary, int? statusCode = null, string? title = null,
        string? type = null, string? detail = null, string? instance = null) =>
        new(modelStateDictionary) { Status = statusCode ?? 400, Title = title };
}

public class Escenario
{
    public const string ClaveServicio = "clave-test";

    public RepoMultasFalso Repo { get; } = new();
    public NotificacionesFalso Notificaciones { get; } = new();

    public MultasController CrearControlador(int usuarioId = 1, bool esAdmin = false, string? claveServicio = null)
    {
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, usuarioId.ToString()) };
        claims.Add(new Claim(ClaimTypes.Role, esAdmin ? "Administrador" : "Lector"));

        var http = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(claims, "prueba"))
        };
        if (claveServicio is not null) http.Request.Headers["X-Service-Key"] = claveServicio;

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Services:Key"] = ClaveServicio })
            .Build();

        return new MultasController(Repo, Notificaciones, config)
        {
            ControllerContext = new ControllerContext { HttpContext = http },
            ProblemDetailsFactory = new FabricaProblemas()
        };
    }

    public async Task<Multa> AgregarMultaAsync(int usuarioId = 1, int prestamoId = 1, string estado = "Pendiente")
    {
        var multa = new Multa
        {
            PrestamoId = prestamoId,
            UsuarioId = usuarioId,
            DiasAtraso = 3,
            MontoDiario = 500,
            Monto = 1500,
            Estado = estado,
            FechaCreacion = DateTime.Now
        };
        await Repo.AgregarAsync(multa);
        return multa;
    }
}

public static class Ayuda
{
    public static int Codigo(IActionResult resultado) => ((IStatusCodeActionResult)resultado).StatusCode ?? 0;
}

// ---------- Registro interno de multas ----------

public class CrearMultaInternaTests
{
    private static CrearMultaRequest Pedido() => new() { PrestamoId = 5, UsuarioId = 1, DiasAtraso = 3 };

    [Fact]
    public async Task CrearInterna_sinClaveDeServicio_devuelve401()
    {
        var e = new Escenario();

        var resultado = await e.CrearControlador().CrearInterna(Pedido());

        Assert.Equal(401, Ayuda.Codigo(resultado));
        Assert.Empty(e.Repo.Datos);
    }

    [Fact]
    public async Task CrearInterna_conMultaDesactivada_devuelve204_yNoCreaMulta()
    {
        var e = new Escenario();   // por defecto la multa en dinero está desactivada

        var resultado = await e.CrearControlador(claveServicio: Escenario.ClaveServicio).CrearInterna(Pedido());

        Assert.Equal(204, Ayuda.Codigo(resultado));
        Assert.Empty(e.Repo.Datos);
        Assert.Empty(e.Notificaciones.Avisos);
    }

    [Fact]
    public async Task CrearInterna_conMultaActiva_calculaElMonto_yAvisaAlUsuario()
    {
        var e = new Escenario();
        e.Repo.Configuracion.MultaActiva = true;

        var resultado = await e.CrearControlador(claveServicio: Escenario.ClaveServicio).CrearInterna(Pedido());

        Assert.Equal(201, Ayuda.Codigo(resultado));
        var multa = Assert.Single(e.Repo.Datos);
        Assert.Equal(1500m, multa.Monto);          // 3 días x 500
        Assert.Equal("Pendiente", multa.Estado);
        var aviso = Assert.Single(e.Notificaciones.Avisos);
        Assert.Equal("MultaRegistrada", aviso.Tipo);
        Assert.Equal(1, aviso.UsuarioId);
    }

    [Fact]
    public async Task CrearInterna_siElPrestamoYaTieneMulta_devuelve409()
    {
        var e = new Escenario();
        e.Repo.Configuracion.MultaActiva = true;
        await e.AgregarMultaAsync(prestamoId: 5);

        var resultado = await e.CrearControlador(claveServicio: Escenario.ClaveServicio).CrearInterna(Pedido());

        Assert.Equal(409, Ayuda.Codigo(resultado));
        Assert.Single(e.Repo.Datos);
    }

    [Fact]
    public async Task CrearInterna_siNotificacionesNoResponde_laMultaQuedaRegistrada()
    {
        var e = new Escenario();
        e.Repo.Configuracion.MultaActiva = true;
        e.Notificaciones.Responde = false;

        var resultado = await e.CrearControlador(claveServicio: Escenario.ClaveServicio).CrearInterna(Pedido());

        Assert.Equal(201, Ayuda.Codigo(resultado));
        Assert.Single(e.Repo.Datos);
    }
}

// ---------- Pagar y anular (Administrador) ----------

public class PagarYAnularTests
{
    [Fact]
    public async Task Pagar_unaMultaPendiente_laMarcaComoPagada()
    {
        var e = new Escenario();
        var multa = await e.AgregarMultaAsync();

        var resultado = await e.CrearControlador(esAdmin: true).Pagar(multa.Id);

        Assert.Equal(200, Ayuda.Codigo(resultado));
        Assert.Equal("Pagada", multa.Estado);
    }

    [Fact]
    public async Task Pagar_unaMultaYaPagada_devuelve409()
    {
        var e = new Escenario();
        var multa = await e.AgregarMultaAsync(estado: "Pagada");

        var resultado = await e.CrearControlador(esAdmin: true).Pagar(multa.Id);

        Assert.Equal(409, Ayuda.Codigo(resultado));
    }

    [Fact]
    public async Task Pagar_unaMultaQueNoExiste_devuelve404()
    {
        var e = new Escenario();

        var resultado = await e.CrearControlador(esAdmin: true).Pagar(99);

        Assert.Equal(404, Ayuda.Codigo(resultado));
    }

    [Fact]
    public async Task Anular_conMotivo_laMarcaComoAnulada_yGuardaElMotivo()
    {
        var e = new Escenario();
        var multa = await e.AgregarMultaAsync();

        var resultado = await e.CrearControlador(esAdmin: true)
            .Anular(multa.Id, new AnulacionRequest { Motivo = "Error al registrar la devolución" });

        Assert.Equal(200, Ayuda.Codigo(resultado));
        Assert.Equal("Anulada", multa.Estado);
        Assert.Equal("Error al registrar la devolución", multa.MotivoAnulacion);
    }

    [Fact]
    public async Task Anular_unaMultaPagada_devuelve409()
    {
        var e = new Escenario();
        var multa = await e.AgregarMultaAsync(estado: "Pagada");

        var resultado = await e.CrearControlador(esAdmin: true)
            .Anular(multa.Id, new AnulacionRequest { Motivo = "Motivo cualquiera" });

        Assert.Equal(409, Ayuda.Codigo(resultado));
        Assert.Equal("Pagada", multa.Estado);
    }
}

// ---------- Consultas ----------

public class ConsultasTests
{
    [Fact]
    public async Task PendientesInterna_conMultasPendientes_losInforma()
    {
        var e = new Escenario();
        await e.AgregarMultaAsync(usuarioId: 1, prestamoId: 1);
        await e.AgregarMultaAsync(usuarioId: 1, prestamoId: 2, estado: "Pagada");

        var resultado = await e.CrearControlador(claveServicio: Escenario.ClaveServicio).PendientesInterna(1);

        var ok = Assert.IsType<OkObjectResult>(resultado);
        var cuerpo = Assert.IsType<MultasPendientesResponse>(ok.Value);
        Assert.True(cuerpo.TienePendientes);
        Assert.Equal(1, cuerpo.CantidadPendientes);
        Assert.Equal(1500m, cuerpo.MontoPendiente);
    }

    [Fact]
    public async Task PendientesInterna_sinClaveDeServicio_devuelve401()
    {
        var e = new Escenario();

        var resultado = await e.CrearControlador().PendientesInterna(1);

        Assert.Equal(401, Ayuda.Codigo(resultado));
    }

    [Fact]
    public async Task Obtener_laMultaDeOtroUsuario_siendoLector_estaProhibido()
    {
        var e = new Escenario();
        var multa = await e.AgregarMultaAsync(usuarioId: 2);

        var resultado = await e.CrearControlador(usuarioId: 1).Obtener(multa.Id);

        Assert.IsType<ForbidResult>(resultado);
    }

    [Fact]
    public async Task Obtener_laMultaPropia_devuelve200()
    {
        var e = new Escenario();
        var multa = await e.AgregarMultaAsync(usuarioId: 1);

        var resultado = await e.CrearControlador(usuarioId: 1).Obtener(multa.Id);

        Assert.Equal(200, Ayuda.Codigo(resultado));
    }

    [Fact]
    public async Task Obtener_laMultaDeOtroUsuario_siendoAdministrador_devuelve200()
    {
        var e = new Escenario();
        var multa = await e.AgregarMultaAsync(usuarioId: 2);

        var resultado = await e.CrearControlador(usuarioId: 1, esAdmin: true).Obtener(multa.Id);

        Assert.Equal(200, Ayuda.Codigo(resultado));
    }

    [Fact]
    public async Task ListarMis_devuelveSoloLasMultasDelLector()
    {
        var e = new Escenario();
        await e.AgregarMultaAsync(usuarioId: 1, prestamoId: 1);
        await e.AgregarMultaAsync(usuarioId: 1, prestamoId: 2);
        await e.AgregarMultaAsync(usuarioId: 2, prestamoId: 3);
        var controlador = e.CrearControlador(usuarioId: 1);

        var resultado = await controlador.ListarMis(estado: null);

        var ok = Assert.IsType<OkObjectResult>(resultado);
        Assert.Equal(2, Assert.IsAssignableFrom<IEnumerable<MultaResponse>>(ok.Value).Count());
        Assert.Equal("2", controlador.Response.Headers["X-Total-Count"].ToString());
    }
}

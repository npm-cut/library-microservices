using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using Biblioteca.Prestamos.Clients;
using Biblioteca.Prestamos.Controllers;
using Biblioteca.Prestamos.Dtos;
using Biblioteca.Prestamos.Models;
using Biblioteca.Prestamos.Repositories;
using Xunit;

namespace Prestamos.Tests;

// ---------- Piezas falsas para probar sin base de datos ni otras APIs ----------

public class RepoPrestamosFalso : IPrestamoRepository
{
    public List<Prestamo> Datos { get; } = new();
    public int Activos { get; set; }
    public bool Vencidos { get; set; }
    private int _siguienteId = 1;

    public Task<Prestamo?> ObtenerPorIdAsync(int id) => Task.FromResult(Datos.FirstOrDefault(p => p.Id == id));

    public Task<(List<Prestamo> Items, int Total)> ListarAsync(string? estado, int? usuarioId, bool soloVencidos,
        DateOnly hoy, int page, int pageSize) =>
        Task.FromResult((Items: Datos.ToList(), Total: Datos.Count));

    public Task<int> ContarActivosAsync(int usuarioId) => Task.FromResult(Activos);

    public Task<bool> TieneVencidosAsync(int usuarioId, DateOnly hoy) => Task.FromResult(Vencidos);

    public Task<List<Prestamo>> ListarPorVencerAsync(DateOnly hoy, int dias) => Task.FromResult(new List<Prestamo>());

    public Task AgregarAsync(Prestamo prestamo)
    {
        prestamo.Id = _siguienteId++;
        Datos.Add(prestamo);
        return Task.CompletedTask;
    }

    public Task ActualizarAsync(Prestamo prestamo) => Task.CompletedTask;
}

public class CatalogoFalso : ICatalogoClient
{
    public ResultadoStock Descuento { get; set; } = ResultadoStock.Ok;
    public bool Repone { get; set; } = true;
    public int Descuentos { get; private set; }
    public int Reposiciones { get; private set; }

    public Task<ResultadoStock> DescontarStockAsync(int libroId)
    {
        Descuentos++;
        return Task.FromResult(Descuento);
    }

    public Task<bool> ReponerStockAsync(int libroId)
    {
        Reposiciones++;
        return Task.FromResult(Repone);
    }
}

public class MultasFalso : IMultasClient
{
    public bool? Pendientes { get; set; } = false;
    public bool? ResultadoCrear { get; set; } = true;
    public List<(int PrestamoId, int UsuarioId, int Dias)> Creadas { get; } = new();

    public Task<bool?> TienePendientesAsync(int usuarioId) => Task.FromResult(Pendientes);

    public Task<bool?> CrearMultaAsync(int prestamoId, int usuarioId, int diasAtraso)
    {
        Creadas.Add((prestamoId, usuarioId, diasAtraso));
        return Task.FromResult(ResultadoCrear);
    }
}

public class ReservasFalso : IReservasClient
{
    public bool? Resultado { get; set; } = false;
    public List<int> Activadas { get; } = new();

    public Task<bool?> ActivarSiguienteAsync(int libroId)
    {
        Activadas.Add(libroId);
        return Task.FromResult(Resultado);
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
    public RepoPrestamosFalso Repo { get; } = new();
    public CatalogoFalso Catalogo { get; } = new();
    public MultasFalso Multas { get; } = new();
    public ReservasFalso Reservas { get; } = new();

    public static DateOnly Hoy => DateOnly.FromDateTime(DateTime.Now);

    public PrestamosController CrearControlador(int usuarioId = 1)
    {
        var http = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, usuarioId.ToString()) }, "prueba"))
        };
        var config = new ConfigurationBuilder().Build();
        return new PrestamosController(Repo, Catalogo, Multas, Reservas, config)
        {
            ControllerContext = new ControllerContext { HttpContext = http },
            ProblemDetailsFactory = new FabricaProblemas()
        };
    }

    public async Task<Prestamo> AgregarPrestamoActivoAsync(int diasParaVencer)
    {
        var prestamo = new Prestamo
        {
            UsuarioId = 1,
            LibroId = 7,
            FechaPrestamo = Hoy.AddDays(diasParaVencer - 14),
            FechaVencimiento = Hoy.AddDays(diasParaVencer),
            Estado = "Activo"
        };
        await Repo.AgregarAsync(prestamo);
        return prestamo;
    }
}

public static class Ayuda
{
    public static int Codigo(IActionResult resultado) => ((IStatusCodeActionResult)resultado).StatusCode ?? 0;
}

// ---------- Solicitar un préstamo ----------

public class SolicitarPrestamoTests
{
    private static PrestamoRequest Pedido() => new() { LibroId = 7 };

    [Fact]
    public async Task Solicitar_conDatosValidos_devuelve201_ConPlazoDe14Dias()
    {
        var e = new Escenario();

        var resultado = await e.CrearControlador().Solicitar(Pedido());

        Assert.Equal(201, Ayuda.Codigo(resultado));
        var prestamo = Assert.Single(e.Repo.Datos);
        Assert.Equal(7, prestamo.LibroId);
        Assert.Equal("Activo", prestamo.Estado);
        Assert.Equal(prestamo.FechaPrestamo.AddDays(14), prestamo.FechaVencimiento);
        Assert.Equal(1, e.Catalogo.Descuentos);
    }

    [Fact]
    public async Task Solicitar_conTresPrestamosActivos_devuelve409_ySinTocarElStock()
    {
        var e = new Escenario { };
        e.Repo.Activos = 3;

        var resultado = await e.CrearControlador().Solicitar(Pedido());

        Assert.Equal(409, Ayuda.Codigo(resultado));
        Assert.Equal(0, e.Catalogo.Descuentos);
        Assert.Empty(e.Repo.Datos);
    }

    [Fact]
    public async Task Solicitar_conPrestamosVencidos_devuelve409()
    {
        var e = new Escenario();
        e.Repo.Vencidos = true;

        var resultado = await e.CrearControlador().Solicitar(Pedido());

        Assert.Equal(409, Ayuda.Codigo(resultado));
        Assert.Empty(e.Repo.Datos);
    }

    [Fact]
    public async Task Solicitar_conMultasPendientes_devuelve409()
    {
        var e = new Escenario();
        e.Multas.Pendientes = true;

        var resultado = await e.CrearControlador().Solicitar(Pedido());

        Assert.Equal(409, Ayuda.Codigo(resultado));
        Assert.Empty(e.Repo.Datos);
    }

    [Fact]
    public async Task Solicitar_sinStock_devuelve409_yNoCreaElPrestamo()
    {
        var e = new Escenario();
        e.Catalogo.Descuento = ResultadoStock.SinStock;

        var resultado = await e.CrearControlador().Solicitar(Pedido());

        Assert.Equal(409, Ayuda.Codigo(resultado));
        Assert.Empty(e.Repo.Datos);
    }

    [Fact]
    public async Task Solicitar_siCatalogoNoResponde_devuelve503()
    {
        var e = new Escenario();
        e.Catalogo.Descuento = ResultadoStock.NoDisponible;

        var resultado = await e.CrearControlador().Solicitar(Pedido());

        Assert.Equal(503, Ayuda.Codigo(resultado));
        Assert.Empty(e.Repo.Datos);
    }

    [Fact]
    public async Task Solicitar_siMultasNoResponde_creaElPrestamoIgual()
    {
        var e = new Escenario();
        e.Multas.Pendientes = null;

        var resultado = await e.CrearControlador().Solicitar(Pedido());

        Assert.Equal(201, Ayuda.Codigo(resultado));
        Assert.Single(e.Repo.Datos);
    }
}

// ---------- Devolver un préstamo ----------

public class DevolverPrestamoTests
{
    [Fact]
    public async Task Devolver_enPlazo_noCreaMulta_yActivaLaReserva()
    {
        var e = new Escenario();
        var prestamo = await e.AgregarPrestamoActivoAsync(diasParaVencer: 4);

        var resultado = await e.CrearControlador().Devolver(prestamo.Id);

        Assert.Equal(200, Ayuda.Codigo(resultado));
        Assert.Equal("Devuelto", prestamo.Estado);
        Assert.NotNull(prestamo.FechaDevolucion);
        Assert.Empty(e.Multas.Creadas);
        Assert.Equal(new[] { 7 }, e.Reservas.Activadas);
        Assert.Equal(1, e.Catalogo.Reposiciones);
    }

    [Fact]
    public async Task Devolver_conAtraso_creaLaMultaConLosDiasDeAtraso()
    {
        var e = new Escenario();
        var prestamo = await e.AgregarPrestamoActivoAsync(diasParaVencer: -3);

        var resultado = await e.CrearControlador().Devolver(prestamo.Id);

        Assert.Equal(200, Ayuda.Codigo(resultado));
        var multa = Assert.Single(e.Multas.Creadas);
        Assert.Equal(prestamo.Id, multa.PrestamoId);
        Assert.Equal(1, multa.UsuarioId);
        Assert.Equal(3, multa.Dias);
    }

    [Fact]
    public async Task Devolver_unPrestamoYaDevuelto_devuelve409()
    {
        var e = new Escenario();
        var prestamo = await e.AgregarPrestamoActivoAsync(diasParaVencer: 4);
        prestamo.Estado = "Devuelto";

        var resultado = await e.CrearControlador().Devolver(prestamo.Id);

        Assert.Equal(409, Ayuda.Codigo(resultado));
        Assert.Equal(0, e.Catalogo.Reposiciones);
    }

    [Fact]
    public async Task Devolver_siCatalogoNoResponde_devuelve503_yElPrestamoSigueActivo()
    {
        var e = new Escenario();
        e.Catalogo.Repone = false;
        var prestamo = await e.AgregarPrestamoActivoAsync(diasParaVencer: 4);

        var resultado = await e.CrearControlador().Devolver(prestamo.Id);

        Assert.Equal(503, Ayuda.Codigo(resultado));
        Assert.Equal("Activo", prestamo.Estado);
    }

    [Fact]
    public async Task Devolver_siReservasNoResponde_registraLaDevolucionIgual()
    {
        var e = new Escenario();
        e.Reservas.Resultado = null;
        var prestamo = await e.AgregarPrestamoActivoAsync(diasParaVencer: 4);

        var resultado = await e.CrearControlador().Devolver(prestamo.Id);

        Assert.Equal(200, Ayuda.Codigo(resultado));
        Assert.Equal("Devuelto", prestamo.Estado);
    }
}

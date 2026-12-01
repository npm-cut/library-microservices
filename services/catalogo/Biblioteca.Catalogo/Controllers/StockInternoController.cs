using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Biblioteca.Catalogo.Dtos;
using Biblioteca.Catalogo.Models;
using Biblioteca.Catalogo.Security;

namespace Biblioteca.Catalogo.Controllers;

/// <summary>Endpoints internos de stock. Solo para otras APIs, con la cabecera X-Service-Key.</summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/internal/libros")]
[AllowAnonymous]
public class StockInternoController : ControllerBase
{
    private readonly BibliotecaDbContext _context;
    private readonly IConfiguration _config;

    public StockInternoController(BibliotecaDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    /// <summary>Descuenta stock al crear un prestamo. Responde 409 si no hay stock suficiente.</summary>
    [HttpPost("{id:int}/stock/descuento")]
    [ProducesResponseType(typeof(StockResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Descontar(int id, [FromBody] StockOperacionRequest? solicitud)
    {
        if (!ClaveInterna.EsValida(Request, _config))
            return Problem(statusCode: 401, title: "No autorizado",
                detail: "Falta o es invalida la cabecera X-Service-Key.");

        var cantidad = solicitud?.Cantidad ?? 1;

        // Descuento atomico: solo se aplica si hay stock suficiente
        var filas = await _context.Libros
            .Where(l => l.Id == id && l.Stock >= cantidad)
            .ExecuteUpdateAsync(s => s.SetProperty(l => l.Stock, l => l.Stock - cantidad));

        if (filas == 0)
        {
            var existe = await _context.Libros.AnyAsync(l => l.Id == id);
            return existe
                ? Problem(statusCode: 409, title: "Sin stock", detail: "No hay stock suficiente del libro.")
                : Problem(statusCode: 404, title: "No encontrado", detail: $"No existe el libro {id}.");
        }

        var stock = await _context.Libros.AsNoTracking()
            .Where(l => l.Id == id).Select(l => l.Stock).FirstAsync();
        return Ok(new StockResponse { LibroId = id, Stock = stock });
    }

    /// <summary>Repone stock al registrar una devolucion.</summary>
    [HttpPost("{id:int}/stock/reposicion")]
    [ProducesResponseType(typeof(StockResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Reponer(int id, [FromBody] StockOperacionRequest? solicitud)
    {
        if (!ClaveInterna.EsValida(Request, _config))
            return Problem(statusCode: 401, title: "No autorizado",
                detail: "Falta o es invalida la cabecera X-Service-Key.");

        var cantidad = solicitud?.Cantidad ?? 1;

        var filas = await _context.Libros
            .Where(l => l.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(l => l.Stock, l => l.Stock + cantidad));

        if (filas == 0)
            return Problem(statusCode: 404, title: "No encontrado", detail: $"No existe el libro {id}.");

        var stock = await _context.Libros.AsNoTracking()
            .Where(l => l.Id == id).Select(l => l.Stock).FirstAsync();
        return Ok(new StockResponse { LibroId = id, Stock = stock });
    }
}

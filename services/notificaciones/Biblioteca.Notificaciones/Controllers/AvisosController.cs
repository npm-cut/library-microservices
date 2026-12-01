using System.Security.Claims;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Biblioteca.Notificaciones.Dtos;
using Biblioteca.Notificaciones.Repositories;

namespace Biblioteca.Notificaciones.Controllers;

/// <summary>Bandeja de avisos del usuario autenticado.</summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class AvisosController : ControllerBase
{
    private readonly IAvisoRepository _repo;

    public AvisosController(IAvisoRepository repo) => _repo = repo;

    private int? UsuarioActual()
    {
        var valor = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue("sub")
                    ?? User.FindFirstValue("id");
        return int.TryParse(valor, out var id) ? id : null;
    }

    /// <summary>Lista los avisos del usuario autenticado (RF-29).</summary>
    [HttpGet("mios")]
    [ProducesResponseType(typeof(List<AvisoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AvisoResponse>>> ListarMios(
        [FromQuery] bool soloNoLeidos = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var usuarioId = UsuarioActual();
        if (usuarioId is null) return Unauthorized();

        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 1;
        if (pageSize > 100) pageSize = 100;

        var (items, total) = await _repo.ListarPorUsuarioAsync(usuarioId.Value, soloNoLeidos, page, pageSize);
        Response.Headers["X-Total-Count"] = total.ToString();
        return Ok(items.Select(a => a.ToResponse()).ToList());
    }

    /// <summary>Obtiene un aviso. Solo lo puede ver su dueño.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AvisoResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<AvisoResponse>> Obtener(int id)
    {
        var usuarioId = UsuarioActual();
        if (usuarioId is null) return Unauthorized();

        var aviso = await _repo.ObtenerAsync(id);
        if (aviso is null) return Problem(statusCode: 404, title: "Aviso no encontrado.");
        if (aviso.UsuarioId != usuarioId) return Problem(statusCode: 403, title: "Este aviso pertenece a otro usuario.");
        return Ok(aviso.ToResponse());
    }

    /// <summary>Marca un aviso como leído (RF-31).</summary>
    [HttpPatch("{id:int}/leido")]
    [ProducesResponseType(typeof(AvisoResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<AvisoResponse>> MarcarLeido(int id)
    {
        var usuarioId = UsuarioActual();
        if (usuarioId is null) return Unauthorized();

        var aviso = await _repo.ObtenerAsync(id);
        if (aviso is null) return Problem(statusCode: 404, title: "Aviso no encontrado.");
        if (aviso.UsuarioId != usuarioId) return Problem(statusCode: 403, title: "Este aviso pertenece a otro usuario.");

        aviso.Leido = true;
        await _repo.ActualizarAsync(aviso);
        return Ok(aviso.ToResponse());
    }

    /// <summary>Elimina un aviso de la bandeja.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var usuarioId = UsuarioActual();
        if (usuarioId is null) return Unauthorized();

        var aviso = await _repo.ObtenerAsync(id);
        if (aviso is null) return Problem(statusCode: 404, title: "Aviso no encontrado.");
        if (aviso.UsuarioId != usuarioId) return Problem(statusCode: 403, title: "Este aviso pertenece a otro usuario.");

        await _repo.EliminarAsync(aviso);
        return NoContent();
    }
}

using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Biblioteca.Multas.Dtos;
using Biblioteca.Multas.Repositories;

namespace Biblioteca.Multas.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/configuracion-multa")]
[Authorize(Roles = "Administrador")]
public class ConfiguracionMultaController : ControllerBase
{
    private readonly IMultaRepository _multas;

    public ConfiguracionMultaController(IMultaRepository multas)
    {
        _multas = multas;
    }

    /// <summary>Obtiene la configuracion de la multa.</summary>
    [HttpGet]
    public async Task<IActionResult> Obtener()
    {
        var c = await _multas.ObtenerConfiguracionAsync();
        return Ok(new ConfiguracionMultaResponse { MultaActiva = c.MultaActiva, MontoDiario = c.MontoDiario });
    }

    /// <summary>Activa o desactiva la multa y cambia su monto diario.</summary>
    [HttpPut]
    public async Task<IActionResult> Actualizar([FromBody] ConfiguracionMultaRequest solicitud)
    {
        var c = await _multas.ObtenerConfiguracionAsync();
        c.MultaActiva = solicitud.MultaActiva;
        c.MontoDiario = solicitud.MontoDiario;
        await _multas.GuardarConfiguracionAsync(c);
        return Ok(new ConfiguracionMultaResponse { MultaActiva = c.MultaActiva, MontoDiario = c.MontoDiario });
    }
}

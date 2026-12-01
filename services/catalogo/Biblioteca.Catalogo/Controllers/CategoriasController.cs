using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Biblioteca.Catalogo.Dtos;
using Biblioteca.Catalogo.Models;
using Biblioteca.Catalogo.Repositories;

namespace Biblioteca.Catalogo.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    [ProducesResponseType(401)]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaRepository _repo;

        public CategoriasController(ICategoriaRepository repo)
        {
            _repo = repo;
        }

        private static CategoriaResponseDto ToResponse(Categoria c) => new()
        {
            Id = c.Id,
            Nombre = c.Nombre
        };

        /// <summary>Lista todas las categorías.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CategoriaResponseDto>), 200)]
        public async Task<ActionResult<IEnumerable<CategoriaResponseDto>>> GetCategorias()
        {
            var categorias = await _repo.GetAllAsync();
            return Ok(categorias.Select(ToResponse));
        }

        /// <summary>Obtiene una categoría por su ID.</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CategoriaResponseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<CategoriaResponseDto>> GetCategoria(int id)
        {
            var categoria = await _repo.GetByIdAsync(id);
            if (categoria == null)
                return NotFound(new { mensaje = $"No existe la categoría con id {id}" });

            return Ok(ToResponse(categoria));
        }

        /// <summary>Crea una categoría nueva (solo admin).</summary>
        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ProducesResponseType(typeof(CategoriaResponseDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(403)]
        [ProducesResponseType(409)]

        public async Task<ActionResult<CategoriaResponseDto>> PostCategoria(CategoriaRequestDto dto)
        {
            if (await _repo.NombreExistsAsync(dto.Nombre))
                return Conflict(new { mensaje = "Ya existe una categoría con ese nombre" });

            var categoria = new Categoria { Nombre = dto.Nombre };
            await _repo.AddAsync(categoria);

            return CreatedAtAction(nameof(GetCategoria), new { id = categoria.Id }, ToResponse(categoria));
        }

        /// <summary>Actualiza una categoría existente (solo admin).</summary>
        [Authorize(Roles = "Administrador")]
        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> PutCategoria(int id, CategoriaRequestDto dto)
        {
            var categoria = await _repo.GetByIdAsync(id);
            if (categoria == null)
                return NotFound(new { mensaje = $"No existe la categoría con id {id}" });

            if (await _repo.NombreExistsAsync(dto.Nombre, excludeId: id))
                return Conflict(new { mensaje = "Ya existe otra categoría con ese nombre" });

            categoria.Nombre = dto.Nombre;
            await _repo.UpdateAsync(categoria);

            return NoContent();
        }

        /// <summary>Elimina una categoría (solo admin). No se puede si tiene libros.</summary>
        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            if (await _repo.TieneLibrosAsync(id))
                return Conflict(new { mensaje = "No se puede eliminar: la categoría tiene libros asociados" });

            if (!await _repo.DeleteAsync(id))
                return NotFound(new { mensaje = $"No existe la categoría con id {id}" });

            return NoContent();
        }
    }
}
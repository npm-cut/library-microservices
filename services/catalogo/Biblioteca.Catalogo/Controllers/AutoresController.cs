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
    public class AutoresController : ControllerBase
    {
        private readonly IAutorRepository _repo;

        public AutoresController(IAutorRepository repo)
        {
            _repo = repo;
        }

        private static AutorResponseDto ToResponse(Autore a) => new()
        {
            Id = a.Id,
            Nombre = a.Nombre,
            Nacionalidad = a.Nacionalidad
        };

        /// <summary>Lista todos los autores.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<AutorResponseDto>), 200)]
        public async Task<ActionResult<IEnumerable<AutorResponseDto>>> GetAutores()
        {
            var autores = await _repo.GetAllAsync();
            return Ok(autores.Select(ToResponse));
        }

        /// <summary>Obtiene un autor por su ID.</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(AutorResponseDto), 200)]
        [ProducesResponseType(404)]

        public async Task<ActionResult<AutorResponseDto>> GetAutor(int id)
        {
            var autor = await _repo.GetByIdAsync(id);
            if (autor == null)
                return NotFound(new { mensaje = $"No existe el autor con id {id}" });

            return Ok(ToResponse(autor));
        }

        /// <summary>Crea un autor nuevo (solo admin).</summary>
        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ProducesResponseType(typeof(AutorResponseDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(403)]

        public async Task<ActionResult<AutorResponseDto>> PostAutor(AutorRequestDto dto)
        {
            var autor = new Autore
            {
                Nombre = dto.Nombre,
                Nacionalidad = dto.Nacionalidad
            };

            await _repo.AddAsync(autor);

            return CreatedAtAction(nameof(GetAutor), new { id = autor.Id }, ToResponse(autor));
        }

        /// <summary>Actualiza un autor existente (solo admin).</summary>
        [Authorize(Roles = "Administrador")]
        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> PutAutor(int id, AutorRequestDto dto)
        {
            var autor = await _repo.GetByIdAsync(id);
            if (autor == null)
                return NotFound(new { mensaje = $"No existe el autor con id {id}" });

            autor.Nombre = dto.Nombre;
            autor.Nacionalidad = dto.Nacionalidad;
            await _repo.UpdateAsync(autor);

            return NoContent();
        }

        /// <summary>Elimina un autor (solo admin). No se puede si tiene libros.</summary>
        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> DeleteAutor(int id)
        {
            if (await _repo.TieneLibrosAsync(id))
                return Conflict(new { mensaje = "No se puede eliminar: el autor tiene libros asociados" });

            if (!await _repo.DeleteAsync(id))
                return NotFound(new { mensaje = $"No existe el autor con id {id}" });

            return NoContent();
        }
    }
}
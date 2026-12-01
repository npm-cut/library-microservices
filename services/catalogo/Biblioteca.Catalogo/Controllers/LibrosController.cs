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
    [Route("api/v{version:ApiVersion}/[controller]")]
    [Authorize]
    [ProducesResponseType(401)]
    public class LibrosController : ControllerBase
    {
        private readonly ILibroRepository _repo;

        public LibrosController(ILibroRepository repo)
        {
            _repo = repo;
        }
        private static LibroResponseDto ToResponse(Libro l) => new()
        {
            Id = l.Id,
            Titulo = l.Titulo,
            Isbn = l.Isbn,
            anioPublicacion = l.AnioPublicacion,
            Stock = l.Stock,
            AutorId = l.AutorId,
            CategoriaId = l.CategoriaId
        };
        // GET: api/Libros -- Cualquier usuario autenticado puede ver la lista de libros
        /// <summary>Obtiene la lista de libros.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<LibroResponseDto>), 200)]
        public async Task<ActionResult<IEnumerable<LibroResponseDto>>> GetLibros()
        {
            // throw new Exception("prueba de error");   // temporal para forzar un error y probar el middleware de manejo de errores
            var libros = await _repo.GetAllAsync();
            return Ok(libros.Select(ToResponse));
        }

        // GET: api/Libros/ -- Cualquier usuario autenticado puede ver la lista de libros
        /// <summary>Obtiene un libro por su ID.</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(LibroResponseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<LibroResponseDto>> GetLibro(int id)
        {
            var libro = await _repo.GetByIdAsync(id);
            if(libro == null)
                return NotFound(new { mensaje = $"No existe el libro con id {id}" });

            return Ok(ToResponse(libro));
        }

        // PUT: api/Libros/5 - Solo admin
        /// <summary>Actualiza un libro existente (solo admin) .</summary>
        [Authorize(Roles = "Administrador")]
        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> PutLibro(int id, LibroRequestDto dto)
        {
            var libro = await _repo.GetByIdAsync(id);
            if(libro == null)
                return NotFound(new { mensaje = $"No existe el libro con id {id}" });

            if(await _repo.IsbnExistsAsync(dto.Isbn, excludeId: id))
                return Conflict(new {mensaje = $"Ya existe un libro con ese ISBN " });
            if(!await _repo.AutorExistsAsync(dto.AutorId))
                return BadRequest(new { mensaje = $"El autor indicado no existe" });
            if (!await _repo.CategoriaExistsAsync(dto.CategoriaId))
                return BadRequest(new { mensaje = $"La categoria indicada no existe" });

            libro.Titulo = dto.Titulo;
            libro.Isbn = dto.Isbn;
            libro.AnioPublicacion = dto.anioPublicacion;
            libro.Stock = dto.Stock;
            libro.AutorId = dto.AutorId;
            libro.CategoriaId = dto.CategoriaId;

            await _repo.UpdateAsync(libro);

            return NoContent();

        }

        // POST: api/Libros
        /// <summary>Agrega un nuevo libro (solo admin).</summary>
        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ProducesResponseType(typeof(LibroResponseDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(403)]
        [ProducesResponseType(409)]
        public async Task<ActionResult<LibroResponseDto>> PostLibro(LibroRequestDto dto)
        {
            // 409 si el ISBN ya existe
            if(await _repo.IsbnExistsAsync(dto.Isbn))
                return Conflict(new { mensaje = $"Ya existe un libro con ese ISBN" });

            // 400 si el autor o la categoria no existen
            if(!await _repo.AutorExistsAsync(dto.AutorId))
                return BadRequest(new { mensaje = $"El autor indicado no existe" });
            if(!await _repo.CategoriaExistsAsync(dto.CategoriaId))
                return BadRequest(new { mensaje = $"La categoria indicada no existe" });

            var libro = new Libro
            {
                Titulo = dto.Titulo,
                Isbn = dto.Isbn,
                AnioPublicacion = dto.anioPublicacion,
                Stock = dto.Stock,
                AutorId = dto.AutorId,
                CategoriaId = dto.CategoriaId
            };

            await _repo.AddAsync(libro);

            return CreatedAtAction(nameof(GetLibro), new { id = libro.Id }, ToResponse(libro));
        }

        // DELETE: api/Libros/5
        /// <summary>Elimina un libro existente (solo admin).</summary>
        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id}")]
        // DeleteLibro
        [ProducesResponseType(204)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteLibro(int id)
        {
            if(!await _repo.DeleteAsync(id))
                return NotFound(new { mensaje = $"No existe el libro con id {id}" });
        

            return NoContent();
        }
    }
}
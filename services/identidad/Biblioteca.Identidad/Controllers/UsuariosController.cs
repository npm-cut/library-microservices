using System.Security.Claims;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Biblioteca.Identidad.Dtos;
using Biblioteca.Identidad.Models;
using Biblioteca.Identidad.Repositories;

namespace Biblioteca.Identidad.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize(Roles = "Administrador")] // todo este controlador es solo para admin
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioRepository _repo;

        public UsuariosController(IUsuarioRepository repo)
        {
            _repo = repo;
        }

        /// <summary>Lista los usuarios con su rol (solo admin).</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<UsuarioResponseDto>), 200)]
        public async Task<ActionResult<IEnumerable<UsuarioResponseDto>>> GetUsuarios()
        {
            var usuarios = await _repo.GetAllAsync();

            return Ok(usuarios.Select(u => new UsuarioResponseDto
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Email = u.Email,
                Rol = u.Rol.Nombre
            }));
        }

        /// <summary>Crea un usuario asignándole un rol (solo admin).</summary>
        [HttpPost]
        [ProducesResponseType(typeof(UsuarioResponseDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> PostUsuario(UsuarioCreateDto dto)
        {
            if (await _repo.EmailExistsAsync(dto.Email))
                return Conflict(new { mensaje = "El email ya está registrado" });

            var rol = await _repo.GetRoleByNameAsync(dto.Rol);
            if (rol == null)
                return BadRequest(new { mensaje = "El rol indicado no existe. Use 'Administrador' o 'Lector'" });

            var usuario = new Usuario
            {
                Nombre = dto.Nombre,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RolId = rol.Id
            };

            await _repo.AddAsync(usuario);

            return StatusCode(201, new UsuarioResponseDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Rol = rol.Nombre
            });
        }

        /// <summary>Elimina un usuario (solo admin). No permite eliminar la propia cuenta ni al último administrador.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _repo.GetByIdAsync(id);
            if (usuario == null)
                return NotFound(new { mensaje = "El usuario no existe." });

            var idActual = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (idActual == usuario.Id.ToString())
                return Conflict(new { mensaje = "No puedes eliminar tu propia cuenta." });

            if (usuario.Rol.Nombre == "Administrador" && await _repo.CountByRoleAsync(usuario.RolId) <= 1)
                return Conflict(new { mensaje = "No se puede eliminar al último administrador." });

            await _repo.RemoveAsync(usuario);
            return NoContent();
        }
    }
}
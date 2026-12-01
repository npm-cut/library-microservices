using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Biblioteca.Identidad.Dtos;
using Biblioteca.Identidad.Models;
using Biblioteca.Identidad.Repositories;
using Asp.Versioning;
namespace Biblioteca.Identidad.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:ApiVersion}/[controller]")]
        
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioRepository _repo;
        private readonly IConfiguration _config; // Leemos Jwt: Key, Jwt:Issuer y Jwt:Audience desde appsettings.json

        public AuthController(IUsuarioRepository repo, IConfiguration config)
        {
            _repo = repo;
            _config = config;
        }

        // Post: api/auth/register
        /// <summary>Registra un usuario nuevo.</summary> 
        [HttpPost("register")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            // Verificar si el email ya existe
            if (await _repo.EmailExistsAsync(dto.Email))
            {
                    return Conflict(new {mensaje = "El email ya está registrado." });
            }
            // Todo usuario nuevo parte como lector, el rol de Administrador se le asigna manualmente en la base de datos.
            var rol = await _repo.GetRoleByNameAsync("Lector");
            if (rol == null)
            {
                return Problem("No existe el rol 'Lector en la base de datos'");
            }
            // Crear un nuevo usuario
            var usuario = new Usuario
            {
                Nombre = dto.Nombre,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), // Hashear la contraseña
                RolId = rol.Id
            };
            await _repo.AddAsync(usuario);
            return StatusCode(201, new { usuario.Id, usuario.Nombre, usuario.Email, Rol = rol.Nombre });
        }

        // POST: api/auth/login
        /// <summary>Inicia sesión y devuelve un token JWT.</summary>
        [HttpPost("login")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var usuario = await _repo.GetByEmailAsync(dto.Email);

            if(usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Password, usuario.PasswordHash))
                return Unauthorized(new { mensaje = "Email o contraseña incorrectos." });
            
            var expira = DateTime.Now.AddHours(2);
            return Ok(new
            {
                token = GenerarToken(usuario, expira),
                tipo = "Bearer",
                expiraEn = expira,
                usuarioId = usuario.Id,
                rol = usuario.Rol.Nombre
            });

        }

        private string GenerarToken(Usuario usuario, DateTime expira)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nombre),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Rol.Nombre)

            };

            // La clave secreta se obtiene desde appsettings.json, en la sección Jwt:Key. Se convierte a bytes y se utiliza para crear una instancia de SymmetricSecurityKey.
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var credenciales = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Armamos el token: quien lo emite, para quien es, los claims, la fecha de expiración y las credenciales.

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expira,
                signingCredentials: credenciales);

            return new JwtSecurityTokenHandler().WriteToken(token
            );
        }
    }
}

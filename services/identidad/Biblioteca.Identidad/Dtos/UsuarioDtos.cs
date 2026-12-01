using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Identidad.Dtos
{
    public class UsuarioCreateDto
    {
        [Required, StringLength(100)]
        public string Nombre { get; set; } = null!;

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = null!;

        [Required, MinLength(6)]
        public string Password { get; set; } = null!;

        [Required]
        public string Rol { get; set; } = null!; // "Administrador" o "Lector"
    }

    public class UsuarioResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Rol { get; set; } = null!;
    }
}
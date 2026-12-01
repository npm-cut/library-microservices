using System.ComponentModel.DataAnnotations;
namespace Biblioteca.Identidad.Dtos
{
    // Dto = Clase que se utiliza para transferir datos entre capas de la aplicación, en este caso para la autenticación.
    // No tiene Id ni RolId porque no se necesita para el login, solo se necesita el email y la contraseña.
    public class RegisterDto
    {
        [Required, StringLength(100)]
        public string Nombre { get; set; } = null!;
        [Required, EmailAddress, StringLength(150)]
       
        public string Email { get; set; } = null!;
        [Required, MinLength(6)]
        public string Password { get; set; } = null!;
    }

    public class LoginDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = null!;
        [Required]
        public string Password { get; set; } = null!;
    }
    
        
}

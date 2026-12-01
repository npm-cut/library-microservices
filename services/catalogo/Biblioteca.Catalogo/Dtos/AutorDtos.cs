using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Catalogo.Dtos
{
    public class AutorRequestDto
    {
        [Required, StringLength(100)]
        public string Nombre { get; set; } = null!;

        [StringLength(60)]
        public string? Nacionalidad { get; set; }
    }

    public class AutorResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Nacionalidad { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Catalogo.Dtos
{
    public class CategoriaRequestDto
    {
        [Required, StringLength(80)]
        public string Nombre { get; set; } = null!;
    }

    public class CategoriaResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
    }
}
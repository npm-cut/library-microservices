using System.ComponentModel.DataAnnotations;
namespace Biblioteca.Catalogo.Dtos
{
    public class LibroRequestDto
    {
        [Required, StringLength(200)]
        public string Titulo { get; set; } = null!;
        [Required, StringLength(20)]
        public string Isbn { get; set; } = null!;
        [Range(1000,2100, ErrorMessage = "El año de publicacion no es valido")]
        public int? anioPublicacion { get; set; }

        [Range(0, 100000, ErrorMessage = "El stock no puede ser negativo.")]
        public int Stock { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un autor válido.")]
        public int AutorId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una categoría válida.")]
        public int CategoriaId { get; set; }
    }
    public class LibroResponseDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = null!;
        public string Isbn { get; set; } = null!;
        public int? anioPublicacion { get; set; }
        public int Stock { get; set; }
        public int AutorId { get; set; }
        public int CategoriaId { get; set; }
    }

}

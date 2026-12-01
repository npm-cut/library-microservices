using System;
using System.Collections.Generic;

namespace Biblioteca.Catalogo.Models;

public partial class Libro
{
    public int Id { get; set; }

    public string Titulo { get; set; } = null!;

    public string Isbn { get; set; } = null!;

    public int? AnioPublicacion { get; set; }

    public int Stock { get; set; }

    public int AutorId { get; set; }

    public int CategoriaId { get; set; }

    public virtual Autore Autor { get; set; } = null!;

    public virtual Categoria Categoria { get; set; } = null!;
}

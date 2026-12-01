using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Catalogo.Dtos;

/// <summary>Cantidad de unidades a descontar o reponer.</summary>
public class StockOperacionRequest
{
    [Range(1, 100000)]
    public int Cantidad { get; set; } = 1;
}

/// <summary>Stock del libro despues de la operacion.</summary>
public class StockResponse
{
    public int LibroId { get; set; }
    public int Stock { get; set; }
}

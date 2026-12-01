namespace Biblioteca.Prestamos.Models;

public partial class Prestamo
{
    public int Id { get; set; }

    // Referencia logica a Identidad (no hay clave foranea entre bases)
    public int UsuarioId { get; set; }

    // Referencia logica a Catalogo (no hay clave foranea entre bases)
    public int LibroId { get; set; }

    public DateOnly FechaPrestamo { get; set; }

    public DateOnly FechaVencimiento { get; set; }

    // Nulo mientras el prestamo sigue activo
    public DateOnly? FechaDevolucion { get; set; }

    // "Activo" o "Devuelto"
    public string Estado { get; set; } = "Activo";
}

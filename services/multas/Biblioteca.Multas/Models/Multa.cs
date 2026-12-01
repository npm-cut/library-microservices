namespace Biblioteca.Multas.Models;

public partial class Multa
{
    public int Id { get; set; }

    // Referencia logica a Prestamos: un prestamo tiene como maximo una multa
    public int PrestamoId { get; set; }

    // Referencia logica a Identidad
    public int UsuarioId { get; set; }

    public int DiasAtraso { get; set; }

    public decimal MontoDiario { get; set; }

    public decimal Monto { get; set; }

    // "Pendiente", "Pagada" o "Anulada"
    public string Estado { get; set; } = "Pendiente";

    public string? MotivoAnulacion { get; set; }

    public DateTime FechaCreacion { get; set; }
}

public partial class ConfiguracionMulta
{
    public int Id { get; set; }

    // La suspension por atraso siempre se aplica; la multa en dinero solo si esta activa
    public bool MultaActiva { get; set; }

    public decimal MontoDiario { get; set; }
}

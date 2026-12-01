namespace Biblioteca.Reservas.Models;

public static class EstadoReserva
{
    public const string Pendiente = "Pendiente";
    public const string Disponible = "Disponible";
    public const string Retirada = "Retirada";
    public const string Cancelada = "Cancelada";
    public const string Expirada = "Expirada";

    public static readonly string[] Todos = { Pendiente, Disponible, Retirada, Cancelada, Expirada };
}

public class Reserva
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int LibroId { get; set; }
    public DateTime FechaReserva { get; set; }
    public DateTime? FechaExpiracion { get; set; }
    public string Estado { get; set; } = EstadoReserva.Pendiente;
}

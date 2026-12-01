namespace Biblioteca.Notificaciones.Models;

public class Aviso
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public bool Leido { get; set; }
    public DateTime FechaCreacion { get; set; }
}

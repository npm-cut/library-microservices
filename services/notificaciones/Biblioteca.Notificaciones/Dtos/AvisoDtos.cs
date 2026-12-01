using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Notificaciones.Dtos;

public class CrearAvisoRequest
{
    [Range(1, int.MaxValue)]
    public int UsuarioId { get; set; }

    [Required]
    [RegularExpression("^(PorVencer|MultaRegistrada|ReservaDisponible)$",
        ErrorMessage = "El tipo debe ser PorVencer, MultaRegistrada o ReservaDisponible.")]
    public string Tipo { get; set; } = string.Empty;

    [Required]
    [StringLength(250, MinimumLength = 1)]
    public string Mensaje { get; set; } = string.Empty;
}

public class AvisoResponse
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public bool Leido { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public class GeneracionVencimientosResponse
{
    public int AvisosCreados { get; set; }
    public List<string> Advertencias { get; set; } = new();
}

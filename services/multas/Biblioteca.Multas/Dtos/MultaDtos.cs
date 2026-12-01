using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Multas.Dtos;

public class MultaResponse
{
    public int Id { get; set; }
    public int PrestamoId { get; set; }
    public int UsuarioId { get; set; }
    public int DiasAtraso { get; set; }
    public decimal MontoDiario { get; set; }
    public decimal Monto { get; set; }
    public string Estado { get; set; } = "Pendiente";
    public string? MotivoAnulacion { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public class CrearMultaRequest
{
    [Range(1, int.MaxValue)]
    public int PrestamoId { get; set; }

    [Range(1, int.MaxValue)]
    public int UsuarioId { get; set; }

    [Range(1, int.MaxValue)]
    public int DiasAtraso { get; set; }
}

public class AnulacionRequest
{
    [Required]
    [StringLength(250, MinimumLength = 5)]
    public string Motivo { get; set; } = null!;
}

public class ConfiguracionMultaRequest
{
    public bool MultaActiva { get; set; }

    [Range(0, 1000000)]
    public decimal MontoDiario { get; set; }
}

public class ConfiguracionMultaResponse
{
    public bool MultaActiva { get; set; }
    public decimal MontoDiario { get; set; }
}

public class MultasPendientesResponse
{
    public int UsuarioId { get; set; }
    public bool TienePendientes { get; set; }
    public int CantidadPendientes { get; set; }
    public decimal MontoPendiente { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Prestamos.Dtos;

/// <summary>Cuerpo para solicitar un prestamo.</summary>
public class PrestamoRequest
{
    [Range(1, int.MaxValue)]
    public int LibroId { get; set; }
}

/// <summary>Datos de un prestamo.</summary>
public class PrestamoResponse
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int LibroId { get; set; }
    public DateOnly FechaPrestamo { get; set; }
    public DateOnly FechaVencimiento { get; set; }
    public DateOnly? FechaDevolucion { get; set; }
    public string Estado { get; set; } = "Activo";
    public bool Vencido { get; set; }
    public int DiasDeAtraso { get; set; }
}

/// <summary>Respuesta al crear un prestamo, con avisos si una API de apoyo no respondio.</summary>
public class PrestamoCreadoResponse
{
    public PrestamoResponse Prestamo { get; set; } = null!;
    public List<string> Advertencias { get; set; } = new();
}

/// <summary>Respuesta al registrar una devolucion.</summary>
public class DevolucionResponse
{
    public PrestamoResponse Prestamo { get; set; } = null!;
    public int DiasDeAtraso { get; set; }
    public bool MultaGenerada { get; set; }
    public bool ReservaActivada { get; set; }
    public List<string> Advertencias { get; set; } = new();
}

/// <summary>Prestamo activo proximo a vencer (lo consulta Notificaciones).</summary>
public class PrestamoPorVencerResponse
{
    public int PrestamoId { get; set; }
    public int UsuarioId { get; set; }
    public int LibroId { get; set; }
    public DateOnly FechaVencimiento { get; set; }
    public int DiasRestantes { get; set; }
}

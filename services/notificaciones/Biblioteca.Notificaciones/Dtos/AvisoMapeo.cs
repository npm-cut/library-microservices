using Biblioteca.Notificaciones.Models;

namespace Biblioteca.Notificaciones.Dtos;

public static class AvisoMapeo
{
    public static AvisoResponse ToResponse(this Aviso a) => new()
    {
        Id = a.Id,
        UsuarioId = a.UsuarioId,
        Tipo = a.Tipo,
        Mensaje = a.Mensaje,
        Leido = a.Leido,
        FechaCreacion = a.FechaCreacion
    };
}

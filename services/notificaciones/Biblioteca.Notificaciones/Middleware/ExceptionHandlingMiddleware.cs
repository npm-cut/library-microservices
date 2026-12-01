using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
namespace Biblioteca.Notificaciones.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Dejar pasar la peticion, si algo falla, cae en el catch
                await _next(context);
            }
            catch(Exception ex)
            {
                // Detalles en el log, no se envia al cliente
                _logger.LogError(ex, "Error no controlado en {Metodo} {Ruta}",
                    context.Request.Method, context.Request.Path);
                    
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                // Respuesta en formato problemsDetails

                var problema = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Error interno del servidor",
                    Detail = "Ocurrio un error inesperado. Intente nuevamente mas tarde.",
                    Instance = context.Request.Path
                };

                await context.Response.WriteAsJsonAsync(problema);
            }
        }
    }
}

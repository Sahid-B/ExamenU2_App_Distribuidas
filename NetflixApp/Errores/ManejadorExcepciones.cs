using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NetflixApp.Servicios;

namespace NetflixApp.Errores;

// Recibe toda excepcion que nadie atendio. El detalle va al log; el cliente recibe
// una respuesta controlada con un codigo de seguimiento (traceId) para ubicarlo.
public class ManejadorExcepciones : IExceptionHandler
{
    private readonly IProblemDetailsService _respuestas;
    private readonly ILogger<ManejadorExcepciones> _logger;

    public ManejadorExcepciones(IProblemDetailsService respuestas, ILogger<ManejadorExcepciones> logger)
    {
        _respuestas = respuestas;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext http, Exception excepcion, CancellationToken cancelacion)
    {
        var error = RespuestaError.Desde(excepcion);
        var ruta = new PathString(http.Features.Get<IExceptionHandlerPathFeature>()?.Path);

        // Sin cabeceras, cuerpo ni parametros: ahi pueden viajar tokens o claves
        if (error.Codigo >= 500)
            _logger.LogError(excepcion, "Error interno {TraceId} en {Metodo} {Ruta}, usuario {Usuario}",
                http.TraceIdentifier, http.Request.Method, ruta.ToUriComponent(),
                http.RequestServices.GetRequiredService<IUsuarioActual>().Nombre);

        // En la interfaz web responde la pagina de ErrorController
        if (!ruta.StartsWithSegments("/api")) return false;

        http.Response.StatusCode = error.Codigo;
        return await _respuestas.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = http,
            ProblemDetails = new ProblemDetails
            {
                Status = error.Codigo, Title = error.Titulo, Detail = error.Detalle
            }
        });
    }
}

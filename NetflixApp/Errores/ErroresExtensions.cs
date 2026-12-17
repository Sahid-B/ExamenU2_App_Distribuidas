using Microsoft.AspNetCore.Mvc;
using NetflixApp.Servicios;

namespace NetflixApp.Errores;

public static class ErroresExtensions
{
    public static IServiceCollection AddManejoErrores(this IServiceCollection servicios)
    {
        // Este registro reemplaza al de AddCatalogo: los controladores no cambian
        servicios.AddScoped(typeof(ContenidoServicio<>));
        servicios.AddScoped(typeof(IContenidoServicio<>), typeof(ContenidoServicioControlado<>));

        servicios.AddExceptionHandler<ManejadorExcepciones>();
        servicios.AddProblemDetails(opciones => opciones.CustomizeProblemDetails = contexto =>
        {
            // El mismo identificador que aparece en el log
            var problema = contexto.ProblemDetails;
            problema.Extensions["traceId"] = contexto.HttpContext.TraceIdentifier;

            // Textos en español para los errores que genera el propio framework
            if (problema is HttpValidationProblemDetails)
                problema.Title = "Datos no válidos";
            else if (problema.Detail == null && problema.Status is int codigo)
                (_, problema.Title, problema.Detail) = RespuestaError.Desde(codigo);
        });

        // Un JSON mal formado no debe revelar nombres de clases internas
        servicios.Configure<JsonOptions>(opciones =>
            opciones.AllowInputFormatterExceptionMessages = false);

        return servicios;
    }

    public static WebApplication UseManejoErrores(this WebApplication app)
    {
        app.Use(RegistrarRechazosAsync);

        // Tambien en desarrollo, para no mostrar la traza de la excepcion en el navegador
        app.UseExceptionHandler(new ExceptionHandlerOptions
        {
            ExceptionHandlingPath = "/error",
            SuppressDiagnosticsCallback = _ => true // ya lo registra ManejadorExcepciones
        });

        // Respuestas sin contenido, como una ruta que no existe
        app.UseWhen(http => http.Request.Path.StartsWithSegments("/api"),
            api => api.UseStatusCodePages());
        app.UseWhen(http => !http.Request.Path.StartsWithSegments("/api"),
            web => web.UseStatusCodePagesWithReExecute("/error", "?codigo={0}"));

        return app;
    }

    // Deja constancia de las solicitudes rechazadas (400, 401, 403, 404, 409)
    private static async Task RegistrarRechazosAsync(HttpContext http, RequestDelegate siguiente)
    {
        await siguiente(http);

        var codigo = http.Response.StatusCode;
        if (codigo is < 400 or >= 500) return;

        http.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("NetflixApp.Errores")
            .LogWarning("Respuesta {Codigo} {TraceId} en {Metodo} {Ruta}, usuario {Usuario}",
                codigo, http.TraceIdentifier, http.Request.Method, http.Request.Path.ToUriComponent(),
                http.RequestServices.GetRequiredService<IUsuarioActual>().Nombre);
    }
}

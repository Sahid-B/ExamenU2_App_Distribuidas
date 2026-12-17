using System.Diagnostics;
using NetflixApp.Servicios;

namespace NetflixApp.Observabilidad;

// Registra cada solicitud al recibirla y al finalizarla, con su codigo HTTP y duracion
public class RegistroSolicitudes
{
    private static readonly EventId Recibida = new(1, "solicitud_recibida");
    private static readonly EventId Finalizada = new(2, "solicitud_finalizada");
    private static readonly EventId Denegado = new(3, "acceso_denegado");

    private readonly RequestDelegate _siguiente;
    private readonly ILogger<RegistroSolicitudes> _logger;

    public RegistroSolicitudes(RequestDelegate siguiente, ILogger<RegistroSolicitudes> logger)
    {
        _siguiente = siguiente;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext http, IUsuarioActual usuario)
    {
        // Los archivos estaticos (css, js, imagenes) no son operaciones
        if (Path.HasExtension(http.Request.Path.Value))
        {
            await _siguiente(http);
            return;
        }

        // La ruta va sin parametros: en ellos viajan los codigos de inicio de sesion
        var metodo = http.Request.Method;
        var ruta = http.Request.Path.ToUriComponent();
        var inicio = Stopwatch.GetTimestamp();

        _logger.LogInformation(Recibida, "Solicitud recibida: {Metodo} {Ruta}", metodo, ruta);

        await _siguiente(http);

        var duracion = Math.Round(Stopwatch.GetElapsedTime(inicio).TotalMilliseconds, 1);
        var codigo = http.Response.StatusCode;

        if (CodigoDenegado(http, ruta) is int denegado)
            _logger.LogWarning(Denegado, "Acceso denegado ({Codigo}): {Metodo} {Ruta}, usuario {Usuario}",
                denegado, metodo, ruta, usuario.Nombre);

        var nivel = codigo >= 500 ? LogLevel.Error : codigo >= 400 ? LogLevel.Warning : LogLevel.Information;
        _logger.Log(nivel, Finalizada,
            "Solicitud finalizada: {Metodo} {Ruta} respondió {Codigo} en {DuracionMs} ms, usuario {Usuario}",
            metodo, ruta, codigo, duracion, usuario.Nombre);
    }

    // En la web, el rechazo llega como una redireccion a Login (401) o a AccesoDenegado (403)
    private static int? CodigoDenegado(HttpContext http, string ruta)
    {
        if (ruta.StartsWith("/Cuenta/AccesoDenegado")) return null;

        var codigo = http.Response.StatusCode;
        if (codigo is 401 or 403) return codigo;
        if (codigo != 302) return null;

        var destino = http.Response.Headers.Location.ToString();
        return destino.Contains("/Cuenta/AccesoDenegado?ReturnUrl") ? 403
            : destino.Contains("/Cuenta/Login?ReturnUrl") ? 401
            : null;
    }
}

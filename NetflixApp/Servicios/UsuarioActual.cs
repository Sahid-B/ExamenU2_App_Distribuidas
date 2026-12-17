namespace NetflixApp.Servicios;

public interface IUsuarioActual
{
    string Nombre { get; }
}

// Obtiene el usuario de la solicitud para que el servicio no dependa de HTTP
public class UsuarioActual : IUsuarioActual
{
    private readonly IHttpContextAccessor _http;

    public UsuarioActual(IHttpContextAccessor http)
    {
        _http = http;
    }

    // El JWT de la API no trae correo: en ese caso se usa el identificador "sub"
    public string Nombre =>
        _http.HttpContext?.User.FindFirst("email")?.Value
        ?? _http.HttpContext?.User.FindFirst("sub")?.Value
        ?? "desconocido";
}

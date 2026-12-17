namespace NetflixApp.Seguridad;

public class Auth0Opciones
{
    public string Domain { get; set; } = "";
    public string ClientId { get; set; } = "";
    public string ClientSecret { get; set; } = "";
    public string Audience { get; set; } = "";

    // Auth0 emite los tokens con la barra final
    public string Emisor => $"https://{Domain}/";

    // Devuelve null si Auth0 no se configuro; si quedo a medias, dice que falta
    public static Auth0Opciones? Leer(IConfiguration configuracion)
    {
        var opciones = configuracion.GetSection("Auth0").Get<Auth0Opciones>() ?? new Auth0Opciones();
        opciones.Domain = opciones.Domain.Replace("https://", "").TrimEnd('/');

        if (opciones.Domain == "" && opciones.ClientId == "" && opciones.ClientSecret == "") return null;

        var faltan = new (string Nombre, string Valor)[]
            {
                ("Auth0__Domain", opciones.Domain),
                ("Auth0__ClientId", opciones.ClientId),
                ("Auth0__ClientSecret", opciones.ClientSecret),
                ("Auth0__Audience", opciones.Audience)
            }
            .Where(x => x.Valor == "")
            .Select(x => x.Nombre)
            .ToList();

        if (faltan.Count > 0)
            throw new InvalidOperationException(
                $"Falta completar en el archivo .env: {string.Join(", ", faltan)}");

        return opciones;
    }
}

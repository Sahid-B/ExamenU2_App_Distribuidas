namespace NetflixApp.Seguridad;

// Par de claves de un proveedor OAuth (Google o GitHub), leido del .env
public record Credenciales(string ClientId, string ClientSecret)
{
    // Devuelve null si el proveedor no se configuro; si quedo a medias, avisa
    public static Credenciales? Leer(IConfiguration configuracion, string proveedor)
    {
        var id = configuracion[$"{proveedor}:ClientId"] ?? "";
        var secreto = configuracion[$"{proveedor}:ClientSecret"] ?? "";

        if (id == "" && secreto == "") return null;
        if (id == "" || secreto == "")
            throw new InvalidOperationException(
                $"Falta completar en el archivo .env: {proveedor}__{(id == "" ? "ClientId" : "ClientSecret")}");

        return new Credenciales(id, secreto);
    }
}

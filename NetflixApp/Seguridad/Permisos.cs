using System.Security.Claims;

namespace NetflixApp.Seguridad;

public static class Permisos
{
    // Auth0 agrega este claim al access token cuando RBAC esta activo.
    // Google y GitHub no manejan permisos: se asigna segun Admin__Correos.
    public const string Claim = "permissions";

    // Permiso definido en la API de Auth0; tambien es el nombre de la politica
    public const string Administrar = "manage:content";

    public static bool EsAdministrador(this ClaimsPrincipal usuario) =>
        usuario.HasClaim(Claim, Administrar);
}

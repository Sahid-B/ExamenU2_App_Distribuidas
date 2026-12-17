using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OAuth;

namespace NetflixApp.Seguridad;

// Interfaz web: inicio de sesion con Auth0, Google o GitHub y sesion en cookie.
// API REST (/api): access token JWT de Auth0 en la cabecera Authorization.
// Cada proveedor se activa solo si sus claves estan en el .env.
public static class AutenticacionExtensions
{
    public static IServiceCollection AddSeguridad(
        this IServiceCollection servicios, IConfiguration configuracion)
    {
        var auth0 = Auth0Opciones.Leer(configuracion);
        var google = Credenciales.Leer(configuracion, Proveedores.Google);
        var gitHub = Credenciales.Leer(configuracion, Proveedores.GitHub);
        var administradores = new Administradores(configuracion);

        var autenticacion = servicios
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(opciones =>
            {
                opciones.LoginPath = "/Cuenta/Login";
                opciones.AccessDeniedPath = "/Cuenta/AccesoDenegado";
                opciones.ExpireTimeSpan = TimeSpan.FromHours(1);
                opciones.SlidingExpiration = false;
            })
            .AddJwtBearer(opciones => ApiJwt.Configurar(opciones, auth0));

        if (auth0 != null)
            autenticacion.AddOpenIdConnect(Proveedores.Auth0, Proveedores.Auth0,
                opciones => LoginAuth0.Configurar(opciones, auth0));

        if (google != null)
            autenticacion.AddOpenIdConnect(Proveedores.Google, Proveedores.Google,
                opciones => LoginGoogle.Configurar(opciones, google, administradores));

        if (gitHub != null)
            autenticacion.AddOAuth(Proveedores.GitHub, Proveedores.GitHub,
                (OAuthOptions opciones) => LoginGitHub.Configurar(opciones, gitHub, administradores));

        servicios.AddAuthorization(opciones =>
            opciones.AddPolicy(Permisos.Administrar, politica => politica
                .RequireAuthenticatedUser()
                .RequireClaim(Permisos.Claim, Permisos.Administrar)));

        return servicios;
    }
}

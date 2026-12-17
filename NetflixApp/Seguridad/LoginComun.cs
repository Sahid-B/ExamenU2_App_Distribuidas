using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace NetflixApp.Seguridad;

// Lo que comparten los tres proveedores
public static class LoginComun
{
    public static void ConfigurarOidc(
        OpenIdConnectOptions opciones, string autoridad, string clientId, string clientSecret)
    {
        opciones.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        opciones.Authority = autoridad;
        opciones.ClientId = clientId;
        opciones.ClientSecret = clientSecret;
        opciones.ResponseType = OpenIdConnectResponseType.Code;
        opciones.ResponseMode = OpenIdConnectResponseMode.Query;
        opciones.UsePkce = true;
        opciones.MapInboundClaims = false;
        opciones.TokenValidationParameters.NameClaimType = "name";
        opciones.PushedAuthorizationBehavior = PushedAuthorizationBehavior.Disable;

        opciones.Scope.Clear();
        opciones.Scope.Add("openid");
        opciones.Scope.Add("profile");
        opciones.Scope.Add("email");

        PermitirHttpLocal(opciones.CorrelationCookie);
        PermitirHttpLocal(opciones.NonceCookie);
    }

    // Con SameSite=Lax el retorno funciona en http://localhost
    public static void PermitirHttpLocal(CookieBuilder cookie)
    {
        cookie.SameSite = SameSiteMode.Lax;
        cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    }

    public static void Completar(HttpContext http, ClaimsIdentity identidad, string proveedor)
    {
        identidad.AddClaim(new Claim(Proveedores.Claim, proveedor));
        Registro(http).LogInformation("Inicio de sesión exitoso con {Proveedor}: {Usuario}",
            proveedor, identidad.FindFirst("sub")?.Value);
    }

    // El detalle queda en el log; al usuario solo se le avisa que fallo
    public static Task RechazarAsync(RemoteFailureContext contexto)
    {
        Registro(contexto.HttpContext).LogWarning("Inicio de sesión rechazado con {Proveedor}: {Motivo}",
            contexto.Scheme.Name, contexto.Failure?.Message);
        contexto.Response.Redirect("/Cuenta/Login?error=true");
        contexto.HandleResponse();
        return Task.CompletedTask;
    }

    private static ILogger Registro(HttpContext http) =>
        http.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("NetflixApp.Seguridad");
}

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using TokenValidadoContext = Microsoft.AspNetCore.Authentication.OpenIdConnect.TokenValidatedContext;

namespace NetflixApp.Seguridad;

// OpenID Connect con Auth0. Los permisos se toman del access token JWT.
public static class LoginAuth0
{
    public static void Configurar(OpenIdConnectOptions opciones, Auth0Opciones auth0)
    {
        LoginComun.ConfigurarOidc(opciones, auth0.Emisor, auth0.ClientId, auth0.ClientSecret);
        opciones.CallbackPath = "/callback";
        opciones.SaveTokens = true;

        opciones.Events = new OpenIdConnectEvents
        {
            OnRedirectToIdentityProvider = contexto =>
            {
                // Sin audience Auth0 devuelve un token opaco en vez de un JWT
                contexto.ProtocolMessage.SetParameter("audience", auth0.Audience);
                return Task.CompletedTask;
            },
            OnTokenValidated = AgregarPermisosDelJwtAsync,
            OnRedirectToIdentityProviderForSignOut = contexto =>
            {
                var volver = $"{contexto.Request.Scheme}://{contexto.Request.Host}/";
                contexto.Response.Redirect(
                    $"{auth0.Emisor}v2/logout?client_id={Uri.EscapeDataString(auth0.ClientId)}" +
                    $"&returnTo={Uri.EscapeDataString(volver)}");
                contexto.HandleResponse();
                return Task.CompletedTask;
            },
            OnRemoteFailure = LoginComun.RechazarAsync
        };
    }

    // Valida el access token con las mismas reglas de la API y copia sus permisos a la sesion
    private static async Task AgregarPermisosDelJwtAsync(TokenValidadoContext contexto)
    {
        var parametros = contexto.HttpContext.RequestServices
            .GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
            .Get(JwtBearerDefaults.AuthenticationScheme)
            .TokenValidationParameters.Clone();

        var auth0 = await contexto.Options.ConfigurationManager!
            .GetConfigurationAsync(contexto.HttpContext.RequestAborted);
        parametros.IssuerSigningKeys = auth0.SigningKeys;

        var resultado = await new JsonWebTokenHandler()
            .ValidateTokenAsync(contexto.TokenEndpointResponse?.AccessToken, parametros);

        if (!resultado.IsValid)
        {
            contexto.Fail($"Access token inválido ({resultado.Exception?.GetType().Name}). " +
                          "Revisa que Auth0__Audience sea el Identifier de la API.");
            return;
        }

        var identidad = (ClaimsIdentity)contexto.Principal!.Identity!;
        identidad.AddClaims(resultado.ClaimsIdentity
            .FindAll(Permisos.Claim)
            .Select(c => new Claim(Permisos.Claim, c.Value)));

        LoginComun.Completar(contexto.HttpContext, identidad, Proveedores.Auth0);
    }
}

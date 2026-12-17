using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OAuth;

namespace NetflixApp.Seguridad;

// OAuth 2.0 (Authorization Code) directo con GitHub. GitHub no entrega ID token,
// asi que los datos del usuario se piden a su API con el access token.
public static class LoginGitHub
{
    public static void Configurar(
        OAuthOptions opciones, Credenciales claves, Administradores administradores)
    {
        opciones.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        opciones.ClientId = claves.ClientId;
        opciones.ClientSecret = claves.ClientSecret;
        opciones.CallbackPath = "/signin-github";
        opciones.AuthorizationEndpoint = "https://github.com/login/oauth/authorize";
        opciones.TokenEndpoint = "https://github.com/login/oauth/access_token";
        opciones.UserInformationEndpoint = "https://api.github.com/user";
        opciones.Scope.Add("read:user");
        opciones.Scope.Add("user:email");
        LoginComun.PermitirHttpLocal(opciones.CorrelationCookie);

        opciones.Events = new OAuthEvents
        {
            OnCreatingTicket = async contexto =>
            {
                using var usuario = await PedirAsync(contexto, opciones.UserInformationEndpoint);
                using var correos = await PedirAsync(contexto, $"{opciones.UserInformationEndpoint}/emails");

                var datos = usuario.RootElement;
                var login = datos.GetProperty("login").GetString()!;
                var nombre = datos.GetProperty("name").GetString();

                var correo = correos.RootElement.EnumerateArray()
                    .Where(c => c.GetProperty("primary").GetBoolean() && c.GetProperty("verified").GetBoolean())
                    .Select(c => c.GetProperty("email").GetString())
                    .FirstOrDefault();

                var identidad = contexto.Identity!;
                identidad.AddClaim(new Claim("sub", datos.GetProperty("id").GetInt64().ToString()));
                identidad.AddClaim(new Claim(identidad.NameClaimType,
                    string.IsNullOrWhiteSpace(nombre) ? login : nombre));
                if (correo != null) identidad.AddClaim(new Claim("email", correo));

                administradores.Asignar(identidad, correo);
                LoginComun.Completar(contexto.HttpContext, identidad, Proveedores.GitHub);
            },
            OnRemoteFailure = LoginComun.RechazarAsync
        };
    }

    private static async Task<JsonDocument> PedirAsync(OAuthCreatingTicketContext contexto, string url)
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, url);
        solicitud.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        solicitud.Headers.UserAgent.ParseAdd("NetflixApp");
        solicitud.Headers.Authorization = new AuthenticationHeaderValue("Bearer", contexto.AccessToken);

        using var respuesta = await contexto.Backchannel.SendAsync(
            solicitud, contexto.HttpContext.RequestAborted);
        respuesta.EnsureSuccessStatusCode();

        return await JsonDocument.ParseAsync(
            await respuesta.Content.ReadAsStreamAsync(contexto.HttpContext.RequestAborted));
    }
}

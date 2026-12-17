using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;

namespace NetflixApp.Seguridad;

// OpenID Connect directo con Google
public static class LoginGoogle
{
    public static void Configurar(
        OpenIdConnectOptions opciones, Credenciales claves, Administradores administradores)
    {
        LoginComun.ConfigurarOidc(opciones, "https://accounts.google.com", claves.ClientId, claves.ClientSecret);
        opciones.CallbackPath = "/signin-google";

        opciones.Events = new OpenIdConnectEvents
        {
            OnRedirectToIdentityProvider = contexto =>
            {
                // Permite elegir otra cuenta de Google en cada inicio de sesion
                contexto.ProtocolMessage.Prompt = "select_account";
                return Task.CompletedTask;
            },
            OnTokenValidated = contexto =>
            {
                var identidad = (ClaimsIdentity)contexto.Principal!.Identity!;

                // Solo se confia en un correo que Google marca como verificado
                if (string.Equals(identidad.FindFirst("email_verified")?.Value, "true",
                        StringComparison.OrdinalIgnoreCase))
                    administradores.Asignar(identidad, identidad.FindFirst("email")?.Value);

                LoginComun.Completar(contexto.HttpContext, identidad, Proveedores.Google);
                return Task.CompletedTask;
            },
            OnRemoteFailure = LoginComun.RechazarAsync
        };
    }
}

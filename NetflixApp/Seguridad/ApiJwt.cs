using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace NetflixApp.Seguridad;

// Valida los JWT que emite Auth0 y responde 401 o 403 en formato problem+json
public static class ApiJwt
{
    public static void Configurar(JwtBearerOptions opciones, Auth0Opciones? auth0)
    {
        // La firma se comprueba con las claves publicas que Auth0 publica (JWKS).
        // Sin Auth0 configurado no hay claves y la API rechaza cualquier token.
        opciones.Authority = auth0?.Emisor;
        opciones.MapInboundClaims = false;
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = auth0?.Emisor,
            ValidateAudience = true,
            ValidAudience = auth0?.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
            NameClaimType = "sub",
            ClockSkew = TimeSpan.Zero
        };

        opciones.Events = new JwtBearerEvents
        {
            OnChallenge = contexto =>
            {
                contexto.HandleResponse();

                var detalle = contexto.AuthenticateFailure switch
                {
                    null => "Falta el token de acceso.",
                    SecurityTokenExpiredException => "El token de acceso caducó.",
                    _ => "El token de acceso no es válido."
                };

                contexto.Response.Headers.WWWAuthenticate = "Bearer";
                return ResponderAsync(contexto.HttpContext, StatusCodes.Status401Unauthorized,
                    "No autenticado", detalle);
            },
            OnForbidden = contexto =>
                ResponderAsync(contexto.HttpContext, StatusCodes.Status403Forbidden,
                    "Acceso denegado", $"Se requiere el permiso {Permisos.Administrar}.")
        };
    }

    private static Task ResponderAsync(HttpContext http, int codigo, string titulo, string detalle)
    {
        http.Response.StatusCode = codigo;
        return http.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = codigo, Title = titulo, Detail = detalle },
            options: null, contentType: "application/problem+json");
    }
}

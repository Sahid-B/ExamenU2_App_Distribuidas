using System.Security.Claims;

namespace NetflixApp.Seguridad;

// Correos con permiso de administrar cuando se entra con Google o GitHub (Admin__Correos).
// Con Auth0 no se usa: ahi el permiso viene firmado dentro del JWT.
public class Administradores
{
    private readonly HashSet<string> _correos;

    public Administradores(IConfiguration configuracion)
    {
        _correos = (configuracion["Admin:Correos"] ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public void Asignar(ClaimsIdentity identidad, string? correoVerificado)
    {
        if (correoVerificado != null && _correos.Contains(correoVerificado))
            identidad.AddClaim(new Claim(Permisos.Claim, Permisos.Administrar));
    }
}

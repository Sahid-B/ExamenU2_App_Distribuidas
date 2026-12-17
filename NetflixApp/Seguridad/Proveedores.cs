namespace NetflixApp.Seguridad;

// Nombres de los esquemas de inicio de sesion
public static class Proveedores
{
    public const string Auth0 = "Auth0";
    public const string Google = "Google";
    public const string GitHub = "GitHub";

    // Claim propio que recuerda con que proveedor se inicio la sesion
    public const string Claim = "proveedor";
}

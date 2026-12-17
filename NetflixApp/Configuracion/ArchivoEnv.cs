namespace NetflixApp.Configuracion;

// Lee el archivo .env (CLAVE=valor) y lo pasa a variables de entorno.
// ASP.NET Core las toma solo: Auth0__Domain equivale a Auth0:Domain.
public static class ArchivoEnv
{
    public static void Cargar(string ruta)
    {
        if (!File.Exists(ruta)) return;

        foreach (var linea in File.ReadAllLines(ruta))
        {
            var texto = linea.Trim();
            var igual = texto.IndexOf('=');
            if (texto.StartsWith('#') || igual <= 0) continue;

            var clave = texto[..igual].Trim();
            var valor = texto[(igual + 1)..].Trim().Trim('"');

            // Una variable ya definida en el sistema tiene prioridad
            if (valor != "" && Environment.GetEnvironmentVariable(clave) == null)
                Environment.SetEnvironmentVariable(clave, valor);
        }
    }
}

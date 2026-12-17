namespace NetflixApp.Observabilidad;

// Estructura de cada registro. Usa los nombres de Elastic Common Schema (ECS),
// para que Kibana reconozca los campos sin configurarlos.
public static class DocumentoLog
{
    public static Dictionary<string, object?> Crear(string categoria, LogLevel nivel, EventId evento,
        IEnumerable<KeyValuePair<string, object?>> campos, string mensaje, Exception? excepcion)
    {
        var documento = new Dictionary<string, object?>
        {
            ["@timestamp"] = DateTime.UtcNow.ToString("O"),
            ["log.level"] = nivel.ToString(),
            ["log.logger"] = categoria,
            ["service.name"] = "netflixapp",
            ["event.action"] = Operacion(categoria, evento, campos),
            ["event.outcome"] = nivel >= LogLevel.Warning ? "failure" : "success",
            ["message"] = mensaje
        };

        foreach (var (clave, valor) in campos) Copiar(documento, clave, valor);

        if (excepcion != null)
        {
            documento["error.type"] = excepcion.GetType().Name;
            documento["error.message"] = excepcion.Message;
            documento["error.stack_trace"] = excepcion.ToString();
        }

        return documento;
    }

    private static void Copiar(Dictionary<string, object?> documento, string clave, object? valor)
    {
        switch (clave)
        {
            case "{OriginalFormat}" or "TraceId" or "Operacion": break; // ya estan en otros campos
            case "Metodo": documento["http.request.method"] = valor; break;
            case "Ruta": documento["url.path"] = valor; break;
            case "Codigo": documento["http.response.status_code"] = valor; break;
            case "Usuario": documento["user.name"] = valor; break;
            case "DuracionMs":
                var ms = Convert.ToDecimal(valor);
                documento["netflixapp.duracion_ms"] = ms + 0.0m; // siempre con decimal, para que el campo sea decimal
                documento["event.duration"] = (long)(ms * 1_000_000); // ECS usa nanosegundos
                break;
            default:
                // Numeros como numeros; lo demas como texto
                if (documento["log.logger"] is string origen && origen.StartsWith("NetflixApp"))
                    documento["netflixapp." + char.ToLowerInvariant(clave[0]) + clave[1..]] =
                        valor is int or long or double ? valor : valor?.ToString();
                break;
        }
    }

    // Nombre de la operacion por el que se filtra en Kibana
    private static string Operacion(
        string categoria, EventId evento, IEnumerable<KeyValuePair<string, object?>> campos) =>
        categoria switch
        {
            "NetflixApp.Observabilidad.RegistroSolicitudes" => evento.Name!,
            "NetflixApp.Seguridad" => "inicio_sesion",
            "NetflixApp.Eventos.ObservadorRegistro" =>
                campos.First(c => c.Key == "Operacion").Value?.ToString() switch
                {
                    "Creado" => "registro_creado",
                    "Editado" => "registro_modificado",
                    _ => "registro_eliminado"
                },
            "NetflixApp.Servicios.RegistroSerieServicio" => "transaccion",
            "NetflixApp.Errores" => "solicitud_rechazada",
            "NetflixApp.Errores.ManejadorExcepciones" => "excepcion",
            _ when categoria.StartsWith("NetflixApp.Servicios") => "error_de_datos",
            _ => "sistema"
        };
}

using System.Text.Json;

namespace NetflixApp.Observabilidad;

// Recibe lo que la aplicacion escribe con ILogger y lo convierte en un documento JSON
public sealed class ElasticLoggerProvider : ILoggerProvider, ISupportExternalScope
{
    private readonly EnvioElastic _envio;
    private IExternalScopeProvider _contexto = new LoggerExternalScopeProvider();

    public ElasticLoggerProvider(EnvioElastic envio)
    {
        _envio = envio;
    }

    public ILogger CreateLogger(string categoria) => new ElasticLogger(this, categoria);

    public void SetScopeProvider(IExternalScopeProvider contexto) => _contexto = contexto;

    public void Dispose() => _envio.Dispose();

    private sealed class ElasticLogger(ElasticLoggerProvider proveedor, string categoria) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState estado) where TState : notnull =>
            proveedor._contexto.Push(estado);

        public bool IsEnabled(LogLevel nivel) => nivel != LogLevel.None;

        public void Log<TState>(LogLevel nivel, EventId evento, TState estado, Exception? excepcion,
            Func<TState, Exception?, string> formato)
        {
            var campos = estado as IEnumerable<KeyValuePair<string, object?>> ?? [];
            var documento = DocumentoLog.Crear(
                categoria, nivel, evento, campos, formato(estado, excepcion), excepcion);

            // ASP.NET Core asigna el mismo RequestId a todo lo que ocurre en una solicitud
            proveedor._contexto.ForEachScope((ambito, doc) =>
            {
                if (ambito is not IEnumerable<KeyValuePair<string, object?>> valores) return;
                foreach (var (clave, valor) in valores)
                    if (clave == "RequestId") doc["http.request.id"] = valor?.ToString();
            }, documento);

            proveedor._envio.Agregar(JsonSerializer.Serialize(documento));
        }
    }
}

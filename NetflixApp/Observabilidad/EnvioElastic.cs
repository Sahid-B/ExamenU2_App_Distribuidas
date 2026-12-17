using System.Text;
using System.Threading.Channels;

namespace NetflixApp.Observabilidad;

// Envia los registros en segundo plano y por lotes, para no hacer esperar a las solicitudes.
// Si Elasticsearch no responde, los conserva en memoria y reintenta; la aplicacion sigue igual.
public sealed class EnvioElastic : IDisposable
{
    private const int Lote = 500;
    private const string Destino = "logs-netflixapp-default/_bulk";

    private readonly Channel<string> _pendientes = Channel.CreateBounded<string>(
        new BoundedChannelOptions(10_000) { FullMode = BoundedChannelFullMode.DropOldest });
    private readonly HttpClient _http;
    private readonly CancellationTokenSource _cierre = new();
    private readonly Task _tarea;
    private bool _avisado;

    public EnvioElastic(Uri servidor)
    {
        _http = new HttpClient { BaseAddress = servidor, Timeout = TimeSpan.FromSeconds(10) };
        _tarea = Task.Run(EnviarAsync);
    }

    public void Agregar(string documento) => _pendientes.Writer.TryWrite(documento);

    private async Task EnviarAsync()
    {
        while (await _pendientes.Reader.WaitToReadAsync())
        {
            var cuerpo = new StringBuilder();
            for (var i = 0; i < Lote && _pendientes.Reader.TryRead(out var documento); i++)
                cuerpo.Append("{\"create\":{}}\n").Append(documento).Append('\n');

            while (!await IntentarAsync(cuerpo.ToString()))
            {
                if (_cierre.IsCancellationRequested) return;
                try { await Task.Delay(TimeSpan.FromSeconds(5), _cierre.Token); }
                catch (OperationCanceledException) { /* ultimo intento antes de cerrar */ }
            }
        }
    }

    // Devuelve false si hay que reintentar
    private async Task<bool> IntentarAsync(string cuerpo)
    {
        try
        {
            using var contenido = new StringContent(cuerpo, Encoding.UTF8, "application/x-ndjson");
            using var respuesta = await _http.PostAsync(Destino, contenido);
            if ((int)respuesta.StatusCode is 429 or >= 500)
                throw new HttpRequestException($"respondió {(int)respuesta.StatusCode}");

            var resultado = await respuesta.Content.ReadAsStringAsync();
            if (!respuesta.IsSuccessStatusCode || resultado.Contains("\"errors\":true"))
                Avisar("rechazó registros");
            else
                _avisado = false;
            return true;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            Avisar($"no está disponible ({ex.Message})");
            return false;
        }
    }

    // Va a la consola y no a ILogger, para que un fallo de envio no genere mas envios
    private void Avisar(string motivo)
    {
        if (_avisado) return;
        _avisado = true;
        Console.Error.WriteLine($"Elasticsearch {motivo}. La aplicación continúa.");
    }

    public void Dispose()
    {
        _pendientes.Writer.TryComplete();
        _cierre.CancelAfter(TimeSpan.FromSeconds(2));
        _tarea.Wait(TimeSpan.FromSeconds(5));
        _http.Dispose();
    }
}

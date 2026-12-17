using System.Collections.Concurrent;

namespace NetflixApp.Eventos;

// Observador 2: guarda en memoria los ultimos cambios para la pagina Actividad
public class ObservadorActividad : IObservadorContenido
{
    private const int Maximo = 50;
    private readonly ConcurrentQueue<EventoContenido> _eventos = new();

    // Del mas reciente al mas antiguo
    public IReadOnlyList<EventoContenido> Recientes => _eventos.Reverse().ToList();

    public Task ActualizarAsync(EventoContenido evento)
    {
        _eventos.Enqueue(evento);
        while (_eventos.Count > Maximo) _eventos.TryDequeue(out _);
        return Task.CompletedTask;
    }
}

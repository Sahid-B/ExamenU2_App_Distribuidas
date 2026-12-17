namespace NetflixApp.Eventos;

public interface INotificadorContenido
{
    Task NotificarAsync(EventoContenido evento);
}

// Sujeto del patron Observer: avisa a todos los observadores sin conocer sus clases concretas
public class NotificadorContenido : INotificadorContenido
{
    private readonly IEnumerable<IObservadorContenido> _observadores;
    private readonly ILogger<NotificadorContenido> _logger;

    public NotificadorContenido(
        IEnumerable<IObservadorContenido> observadores, ILogger<NotificadorContenido> logger)
    {
        _observadores = observadores;
        _logger = logger;
    }

    public async Task NotificarAsync(EventoContenido evento)
    {
        foreach (var observador in _observadores)
        {
            try
            {
                await observador.ActualizarAsync(evento);
            }
            catch (Exception ex)
            {
                // El cambio ya se guardo: un observador que falla no debe afectar a los demas
                _logger.LogError(ex, "Falló el observador {Observador}", observador.GetType().Name);
            }
        }
    }
}

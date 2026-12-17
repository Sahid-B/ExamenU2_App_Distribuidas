namespace NetflixApp.Eventos;

// Observador 1: escribe cada cambio en el log
public class ObservadorRegistro : IObservadorContenido
{
    private readonly ILogger<ObservadorRegistro> _logger;

    public ObservadorRegistro(ILogger<ObservadorRegistro> logger)
    {
        _logger = logger;
    }

    public Task ActualizarAsync(EventoContenido evento)
    {
        _logger.LogInformation("{Entidad} {Id} {Operacion} por {Usuario}: {Titulo}",
            evento.Entidad, evento.Id, evento.Tipo, evento.Usuario, evento.Titulo);
        return Task.CompletedTask;
    }
}

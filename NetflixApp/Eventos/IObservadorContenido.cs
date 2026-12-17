namespace NetflixApp.Eventos;

// Patron Observer: quien quiera reaccionar a un cambio del catalogo implementa esta interfaz
public interface IObservadorContenido
{
    Task ActualizarAsync(EventoContenido evento);
}

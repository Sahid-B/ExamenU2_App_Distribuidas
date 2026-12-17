using NetflixApp.Models;

namespace NetflixApp.Servicios;

public enum Resultado { Correcto, NoExiste, Conflicto }

// Abstraccion de la que dependen los controladores web y los de la API (DIP)
public interface IContenidoServicio<T> where T : class, IContenido
{
    Task<Resultado> CrearAsync(T contenido);

    Task<Resultado> ActualizarAsync(T contenido);

    // Devuelve el contenido eliminado, o null si no existe
    Task<T?> EliminarAsync(long id);
}

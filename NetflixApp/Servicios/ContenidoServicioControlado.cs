using Microsoft.EntityFrameworkCore;
using NetflixApp.Errores;
using NetflixApp.Models;
using Npgsql;

namespace NetflixApp.Servicios;

// Envuelve a ContenidoServicio: valida antes de guardar y traduce los errores de PostgreSQL.
// Lo que no reconoce sigue subiendo hasta ManejadorExcepciones, que responde 500.
public class ContenidoServicioControlado<T> : IContenidoServicio<T> where T : class, IContenido
{
    private readonly ContenidoServicio<T> _servicio;
    private readonly ILogger<ContenidoServicioControlado<T>> _logger;

    public ContenidoServicioControlado(
        ContenidoServicio<T> servicio, ILogger<ContenidoServicioControlado<T>> logger)
    {
        _servicio = servicio;
        _logger = logger;
    }

    public Task<Resultado> CrearAsync(T contenido)
    {
        Validar(contenido);
        return ControlarAsync("crear", () => _servicio.CrearAsync(contenido));
    }

    public Task<Resultado> ActualizarAsync(T contenido)
    {
        Validar(contenido);
        return ControlarAsync("actualizar", () => _servicio.ActualizarAsync(contenido));
    }

    public Task<T?> EliminarAsync(long id) =>
        ControlarAsync("eliminar", () => _servicio.EliminarAsync(id));

    private static void Validar(T contenido)
    {
        if (string.IsNullOrWhiteSpace(contenido.Title))
            throw new ErrorNegocioException(TipoError.Validacion, "El título es obligatorio.");
    }

    private async Task<TSalida> ControlarAsync<TSalida>(string operacion, Func<Task<TSalida>> accion)
    {
        try
        {
            return await accion();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ErrorNegocioException(TipoError.NoExiste,
                "El registro ya no existe. Pudo eliminarlo otro usuario.", ex);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException error
                                           && Traducir(error) is not null)
        {
            // Se registra que regla fallo, no los valores que envio el usuario
            _logger.LogWarning("No se pudo {Operacion} {Entidad}: PostgreSQL {SqlState} {Restriccion}",
                operacion, typeof(T).Name, error.SqlState, error.ConstraintName);

            var (tipo, mensaje) = Traducir(error)!.Value;
            throw new ErrorNegocioException(tipo, mensaje, ex);
        }
    }

    // Clase 22: datos con formato o tamano no admitido
    private static (TipoError, string)? Traducir(PostgresException error) => error.SqlState switch
    {
        PostgresErrorCodes.ForeignKeyViolation =>
            (TipoError.Conflicto, "El registro está relacionado con otro que no existe."),
        PostgresErrorCodes.NotNullViolation or PostgresErrorCodes.CheckViolation =>
            (TipoError.Validacion, "Falta un dato obligatorio o un valor no está permitido."),
        var codigo when codigo.StartsWith("22") =>
            (TipoError.Validacion, "Un dato tiene un formato o tamaño no admitido."),
        _ => null
    };
}

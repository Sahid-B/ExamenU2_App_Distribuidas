namespace NetflixApp.Errores;

public enum TipoError { Validacion, NoExiste, Conflicto }

// Error previsto por los servicios. Su mensaje es apto para mostrarse al cliente;
// la causa tecnica queda en InnerException y solo se usa en el log.
public class ErrorNegocioException : Exception
{
    public TipoError Tipo { get; }

    public ErrorNegocioException(TipoError tipo, string mensaje, Exception? causa = null)
        : base(mensaje, causa)
    {
        Tipo = tipo;
    }
}

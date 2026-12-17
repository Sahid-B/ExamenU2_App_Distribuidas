namespace NetflixApp.Errores;

// Lo unico que ve el cliente: codigo HTTP y textos fijos, nunca el mensaje de una excepcion interna
public record RespuestaError(int Codigo, string Titulo, string Detalle)
{
    public static RespuestaError Desde(Exception excepcion) => excepcion switch
    {
        ErrorNegocioException { Tipo: TipoError.Validacion } e => new(400, "Datos no válidos", e.Message),
        ErrorNegocioException { Tipo: TipoError.NoExiste } e => new(404, "No encontrado", e.Message),
        ErrorNegocioException { Tipo: TipoError.Conflicto } e => new(409, "Conflicto", e.Message),
        BadHttpRequestException e => Desde(e.StatusCode),
        _ => Desde(StatusCodes.Status500InternalServerError)
    };

    public static RespuestaError Desde(int codigo) => codigo switch
    {
        400 => new(400, "Solicitud no válida", "Los datos enviados no son correctos."),
        401 => new(401, "No autenticado", "Inicia sesión para continuar."),
        403 => new(403, "Acceso denegado", "Tu cuenta no tiene permiso para esta acción."),
        404 => new(404, "No encontrado", "La página o el registro que buscas no existe."),
        409 => new(409, "Conflicto", "El cambio choca con datos que ya existen."),
        >= 500 => new(500, "Error interno", "No se pudo completar la solicitud. Inténtalo más tarde."),
        _ => new(codigo, "Solicitud no procesada", "El servidor no pudo aceptar la solicitud.")
    };
}

using NetflixApp.Models;

namespace NetflixApp.Servicios;

// Error es null cuando la transaccion se confirmo
public record ResultadoRegistro(long SerieId, string? Error);

public interface IRegistroSerieServicio
{
    Task<ResultadoRegistro> RegistrarAsync(TvShow serie, Season temporada, bool provocarFallo);
}

using System.ComponentModel.DataAnnotations;

namespace NetflixApp.Models;

// Datos que la API acepta y devuelve, sin exponer las entidades de la BD
public abstract class ContenidoEntrada
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(255, ErrorMessage = "Máximo {1} caracteres.")]
    public string Title { get; set; } = "";

    [StringLength(255, ErrorMessage = "Máximo {1} caracteres.")]
    public string? OriginalTitle { get; set; }

    public DateOnly? ReleaseDate { get; set; }
}

public class PeliculaEntrada : ContenidoEntrada
{
    [Range(0, 100000, ErrorMessage = "Debe estar entre {1} y {2}.")]
    public long? Runtime { get; set; }

    [StringLength(10, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Locale { get; set; }

    public bool? AvailableGlobally { get; set; }
}

public class SerieEntrada : ContenidoEntrada
{
    [StringLength(10, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Locale { get; set; }

    public bool? AvailableGlobally { get; set; }
}

public class TemporadaEntrada : ContenidoEntrada
{
    [Range(0, 100000, ErrorMessage = "Debe estar entre {1} y {2}.")]
    public long? Runtime { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "No puede ser negativo.")]
    public int? SeasonNumber { get; set; }

    [Required(ErrorMessage = "La serie es obligatoria.")]
    public long? TvShowId { get; set; }
}

public record PeliculaSalida(long Id, string Title, string? OriginalTitle, DateOnly? ReleaseDate,
    long? Runtime, string? Locale, bool? AvailableGlobally);

public record SerieSalida(long Id, string Title, string? OriginalTitle, DateOnly? ReleaseDate,
    string? Locale, bool? AvailableGlobally, int Temporadas);

public record TemporadaSalida(long Id, string Title, string? OriginalTitle, DateOnly? ReleaseDate,
    long? Runtime, int? SeasonNumber, long? TvShowId, string? Serie);

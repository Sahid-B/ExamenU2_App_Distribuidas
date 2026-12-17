using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace NetflixApp.Models;

// Validaciones y etiquetas aparte, para no perderlas si se repite el scaffold
[ModelMetadataType(typeof(MovieValidacion))]
public partial class Movie { }

[ModelMetadataType(typeof(TvShowValidacion))]
public partial class TvShow { }

[ModelMetadataType(typeof(SeasonValidacion))]
public partial class Season { }

public abstract class ContenidoValidacion
{
    [Display(Name = "Título")]
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(255, ErrorMessage = "Máximo {1} caracteres.")]
    public object? Title { get; set; }

    [Display(Name = "Título original")]
    [StringLength(255, ErrorMessage = "Máximo {1} caracteres.")]
    public object? OriginalTitle { get; set; }

    [Display(Name = "Fecha de estreno")]
    [DataType(DataType.Date)]
    public object? ReleaseDate { get; set; }
}

public class MovieValidacion : ContenidoValidacion
{
    [Display(Name = "Duración (min)")]
    [Range(0, 100000, ErrorMessage = "Debe estar entre {1} y {2}.")]
    public object? Runtime { get; set; }

    [Display(Name = "Idioma")]
    [StringLength(10, ErrorMessage = "Máximo {1} caracteres.")]
    public object? Locale { get; set; }

    [Display(Name = "Disponible globalmente")]
    public object? AvailableGlobally { get; set; }
}

public class TvShowValidacion : ContenidoValidacion
{
    [Display(Name = "Idioma")]
    [StringLength(10, ErrorMessage = "Máximo {1} caracteres.")]
    public object? Locale { get; set; }

    [Display(Name = "Disponible globalmente")]
    public object? AvailableGlobally { get; set; }
}

public class SeasonValidacion : ContenidoValidacion
{
    [Display(Name = "Duración total (min)")]
    [Range(0, 100000, ErrorMessage = "Debe estar entre {1} y {2}.")]
    public object? Runtime { get; set; }

    [Display(Name = "Número de temporada")]
    [Range(0, int.MaxValue, ErrorMessage = "No puede ser negativo.")]
    public object? SeasonNumber { get; set; }

    [Display(Name = "Serie")]
    [Required(ErrorMessage = "Selecciona una serie.")]
    public object? TvShowId { get; set; }
}

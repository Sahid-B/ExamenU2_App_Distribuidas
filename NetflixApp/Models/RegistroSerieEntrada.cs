using System.ComponentModel.DataAnnotations;

namespace NetflixApp.Models;

// Datos del formulario que registra una serie junto con su primera temporada
public class RegistroSerieEntrada
{
    [Display(Name = "Título de la serie")]
    [Required(ErrorMessage = "El título de la serie es obligatorio.")]
    [StringLength(255, ErrorMessage = "Máximo {1} caracteres.")]
    public string TituloSerie { get; set; } = "";

    [Display(Name = "Título de la temporada")]
    [Required(ErrorMessage = "El título de la temporada es obligatorio.")]
    [StringLength(255, ErrorMessage = "Máximo {1} caracteres.")]
    public string TituloTemporada { get; set; } = "";

    [Display(Name = "Fecha de estreno")]
    public DateOnly? FechaEstreno { get; set; }

    [Display(Name = "Duración total (min)")]
    [Range(0, 100000, ErrorMessage = "Debe estar entre {1} y {2}.")]
    public long? Duracion { get; set; }

    [Display(Name = "Provocar un fallo al guardar la temporada")]
    public bool ProvocarFallo { get; set; }
}

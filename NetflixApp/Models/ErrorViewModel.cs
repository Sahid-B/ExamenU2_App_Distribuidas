namespace NetflixApp.Models;

public class ErrorViewModel
{
    public int Codigo { get; set; } = 500;
    public string Titulo { get; set; } = "Error interno";
    public string Detalle { get; set; } = "No se pudo completar la solicitud. Inténtalo más tarde.";
    public string? RequestId { get; set; }
}

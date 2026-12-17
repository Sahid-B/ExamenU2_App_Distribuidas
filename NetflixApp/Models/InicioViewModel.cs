namespace NetflixApp.Models;

public class InicioViewModel
{
    public int TotalPeliculas { get; set; }
    public int TotalSeries { get; set; }
    public int TotalTemporadas { get; set; }
    public DateOnly? SemanaFin { get; set; }
    public List<ViewSummary> TopPeliculas { get; set; } = new();
    public List<ViewSummary> TopSeries { get; set; } = new();
    public List<Movie> Estrenos { get; set; } = new();
}

public class BusquedaViewModel
{
    public string Texto { get; set; } = "";
    public List<Movie> Peliculas { get; set; } = new();
    public List<TvShow> Series { get; set; } = new();
}

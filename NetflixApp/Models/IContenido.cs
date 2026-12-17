namespace NetflixApp.Models;

// Lo comun a peliculas, series y temporadas, para reutilizar la API
public interface IContenido
{
    long Id { get; }
    string Title { get; }
}

public partial class Movie : IContenido { }
public partial class TvShow : IContenido { }
public partial class Season : IContenido { }

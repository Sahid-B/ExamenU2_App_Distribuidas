using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using NetflixApp.Data;
using NetflixApp.Models;
using NetflixApp.Servicios;

namespace NetflixApp.Controllers.Api;

[Route("api/peliculas")]
public class PeliculasController : ContenidoApiController<Movie, PeliculaEntrada, PeliculaSalida>
{
    public PeliculasController(NetflixContext contexto, IContenidoServicio<Movie> servicio)
        : base(contexto, servicio) { }

    protected override Expression<Func<Movie, PeliculaSalida>> Proyeccion => m =>
        new PeliculaSalida(m.Id, m.Title, m.OriginalTitle, m.ReleaseDate,
            m.Runtime, m.Locale, m.AvailableGlobally);

    protected override void Copiar(PeliculaEntrada entrada, Movie pelicula)
    {
        pelicula.Title = entrada.Title;
        pelicula.OriginalTitle = entrada.OriginalTitle;
        pelicula.ReleaseDate = entrada.ReleaseDate;
        pelicula.Runtime = entrada.Runtime;
        pelicula.Locale = entrada.Locale;
        pelicula.AvailableGlobally = entrada.AvailableGlobally;
    }
}

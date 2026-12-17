using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using NetflixApp.Data;
using NetflixApp.Models;
using NetflixApp.Servicios;

namespace NetflixApp.Controllers.Api;

[Route("api/series")]
public class SeriesController : ContenidoApiController<TvShow, SerieEntrada, SerieSalida>
{
    public SeriesController(NetflixContext contexto, IContenidoServicio<TvShow> servicio)
        : base(contexto, servicio) { }

    protected override Expression<Func<TvShow, SerieSalida>> Proyeccion => t =>
        new SerieSalida(t.Id, t.Title, t.OriginalTitle, t.ReleaseDate,
            t.Locale, t.AvailableGlobally, t.Seasons.Count);

    protected override void Copiar(SerieEntrada entrada, TvShow serie)
    {
        serie.Title = entrada.Title;
        serie.OriginalTitle = entrada.OriginalTitle;
        serie.ReleaseDate = entrada.ReleaseDate;
        serie.Locale = entrada.Locale;
        serie.AvailableGlobally = entrada.AvailableGlobally;
    }
}

using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetflixApp.Data;
using NetflixApp.Models;
using NetflixApp.Servicios;

namespace NetflixApp.Controllers.Api;

[Route("api/temporadas")]
public class TemporadasController : ContenidoApiController<Season, TemporadaEntrada, TemporadaSalida>
{
    public TemporadasController(NetflixContext contexto, IContenidoServicio<Season> servicio)
        : base(contexto, servicio) { }

    protected override Expression<Func<Season, TemporadaSalida>> Proyeccion => s =>
        new TemporadaSalida(s.Id, s.Title, s.OriginalTitle, s.ReleaseDate,
            s.Runtime, s.SeasonNumber, s.TvShowId, s.TvShow == null ? null : s.TvShow.Title);

    protected override async Task ValidarAsync(TemporadaEntrada entrada)
    {
        if (!await Contexto.TvShows.AnyAsync(t => t.Id == entrada.TvShowId))
            ModelState.AddModelError(nameof(entrada.TvShowId), "La serie indicada no existe.");
    }

    protected override void Copiar(TemporadaEntrada entrada, Season temporada)
    {
        temporada.Title = entrada.Title;
        temporada.OriginalTitle = entrada.OriginalTitle;
        temporada.ReleaseDate = entrada.ReleaseDate;
        temporada.Runtime = entrada.Runtime;
        temporada.SeasonNumber = entrada.SeasonNumber;
        temporada.TvShowId = entrada.TvShowId;
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NetflixApp.Data;
using NetflixApp.Models;
using NetflixApp.Seguridad;
using NetflixApp.Servicios;

namespace NetflixApp.Controllers;

[Authorize]
public class SeasonController : Controller
{
    private const int PorPagina = 50;
    private readonly NetflixContext _context;
    private readonly IContenidoServicio<Season> _servicio;

    public SeasonController(NetflixContext context, IContenidoServicio<Season> servicio)
    {
        _context = context;
        _servicio = servicio;
    }

    // GET: Season?buscar=texto&pagina=1
    public async Task<IActionResult> Index(string? buscar, int pagina = 1)
    {
        IQueryable<Season> consulta = _context.Seasons.Include(x => x.TvShow).AsNoTracking();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var patron = $"%{buscar.Trim()}%";
            consulta = consulta.Where(x => EF.Functions.ILike(x.Title, patron)
                || (x.TvShow != null && EF.Functions.ILike(x.TvShow.Title, patron)));
        }

        var total = await consulta.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(total / (double)PorPagina));
        pagina = Math.Clamp(pagina, 1, totalPaginas);

        ViewBag.Buscar = buscar;
        ViewBag.Pagina = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.Total = total;

        return View(await consulta
            .OrderBy(x => x.Title).ThenBy(x => x.Id)
            .Skip((pagina - 1) * PorPagina)
            .Take(PorPagina)
            .ToListAsync());
    }

    // GET: Season/Details/5
    public async Task<IActionResult> Details(long? id)
    {
        if (id == null) return NotFound();

        var season = await _context.Seasons
            .Include(x => x.TvShow)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return season == null ? NotFound() : View(season);
    }

    // GET: Season/Create
    [Authorize(Policy = Permisos.Administrar)]
    public async Task<IActionResult> Create(long? tvShowId)
    {
        await CargarSeriesAsync(tvShowId);
        return View(new Season { TvShowId = tvShowId });
    }

    // POST: Season/Create
    [Authorize(Policy = Permisos.Administrar)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,OriginalTitle,SeasonNumber,ReleaseDate,Runtime,TvShowId")] Season season)
    {
        if (season.TvShowId != null && !await _context.TvShows.AnyAsync(t => t.Id == season.TvShowId))
            ModelState.AddModelError(nameof(Season.TvShowId), "La serie seleccionada no existe.");

        if (ModelState.IsValid)
        {
            await _servicio.CrearAsync(season);

            TempData["Mensaje"] = $"Se creó \"{season.Title}\".";
            return RedirectToAction(nameof(Details), new { id = season.Id });
        }

        await CargarSeriesAsync(season.TvShowId);
        return View(season);
    }

    // GET: Season/Edit/5
    [Authorize(Policy = Permisos.Administrar)]
    public async Task<IActionResult> Edit(long? id)
    {
        if (id == null) return NotFound();

        var season = await _context.Seasons.FindAsync(id);
        if (season == null) return NotFound();

        await CargarSeriesAsync(season.TvShowId);
        return View(season);
    }

    // POST: Season/Edit/5
    [Authorize(Policy = Permisos.Administrar)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, [Bind("Id,Title,OriginalTitle,SeasonNumber,ReleaseDate,Runtime,TvShowId")] Season season)
    {
        if (id != season.Id) return NotFound();

        if (season.TvShowId != null && !await _context.TvShows.AnyAsync(t => t.Id == season.TvShowId))
            ModelState.AddModelError(nameof(Season.TvShowId), "La serie seleccionada no existe.");

        if (ModelState.IsValid)
        {
            if (await _servicio.ActualizarAsync(season) == Resultado.NoExiste) return NotFound();

            TempData["Mensaje"] = $"Se actualizó \"{season.Title}\".";
            return RedirectToAction(nameof(Details), new { id });
        }

        await CargarSeriesAsync(season.TvShowId);
        return View(season);
    }

    // GET: Season/Delete/5
    [Authorize(Policy = Permisos.Administrar)]
    public async Task<IActionResult> Delete(long? id)
    {
        if (id == null) return NotFound();

        var season = await _context.Seasons
            .Include(x => x.TvShow)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return season == null ? NotFound() : View(season);
    }

    // POST: Season/Delete/5
    [Authorize(Policy = Permisos.Administrar)]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var season = await _servicio.EliminarAsync(id);
        if (season == null) return NotFound();

        TempData["Mensaje"] = $"Se eliminó \"{season.Title}\".";
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarSeriesAsync(long? seleccionada)
    {
        var series = await _context.TvShows
            .OrderBy(t => t.Title)
            .Select(t => new { t.Id, t.Title })
            .ToListAsync();

        ViewBag.Series = new SelectList(series, "Id", "Title", seleccionada);
    }
}

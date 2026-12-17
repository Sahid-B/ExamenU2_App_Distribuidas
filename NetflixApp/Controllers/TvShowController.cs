using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetflixApp.Data;
using NetflixApp.Models;
using NetflixApp.Seguridad;
using NetflixApp.Servicios;

namespace NetflixApp.Controllers;

[Authorize]
public class TvShowController : Controller
{
    private const int PorPagina = 50;
    private readonly NetflixContext _context;
    private readonly IContenidoServicio<TvShow> _servicio;

    public TvShowController(NetflixContext context, IContenidoServicio<TvShow> servicio)
    {
        _context = context;
        _servicio = servicio;
    }

    // GET: TvShow?buscar=texto&pagina=1
    public async Task<IActionResult> Index(string? buscar, int pagina = 1)
    {
        IQueryable<TvShow> consulta = _context.TvShows.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var patron = $"%{buscar.Trim()}%";
            consulta = consulta.Where(x => EF.Functions.ILike(x.Title, patron));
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

    // GET: TvShow/Details/5
    public async Task<IActionResult> Details(long? id)
    {
        if (id == null) return NotFound();

        var tvShow = await _context.TvShows
            .Include(x => x.Seasons.OrderBy(s => s.SeasonNumber).ThenBy(s => s.Id))
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return tvShow == null ? NotFound() : View(tvShow);
    }

    // GET: TvShow/Create
    [Authorize(Policy = Permisos.Administrar)]
    public IActionResult Create() => View();

    // POST: TvShow/Create
    [Authorize(Policy = Permisos.Administrar)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,OriginalTitle,ReleaseDate,Locale,AvailableGlobally")] TvShow tvShow)
    {
        if (ModelState.IsValid)
        {
            if (await _servicio.CrearAsync(tvShow) == Resultado.Conflicto) return TituloRepetido(tvShow);

            TempData["Mensaje"] = $"Se creó \"{tvShow.Title}\".";
            return RedirectToAction(nameof(Details), new { id = tvShow.Id });
        }

        return View(tvShow);
    }

    // GET: TvShow/Edit/5
    [Authorize(Policy = Permisos.Administrar)]
    public async Task<IActionResult> Edit(long? id)
    {
        if (id == null) return NotFound();

        var tvShow = await _context.TvShows.FindAsync(id);
        if (tvShow == null) return NotFound();

        return View(tvShow);
    }

    // POST: TvShow/Edit/5
    [Authorize(Policy = Permisos.Administrar)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, [Bind("Id,Title,OriginalTitle,ReleaseDate,Locale,AvailableGlobally")] TvShow tvShow)
    {
        if (id != tvShow.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var resultado = await _servicio.ActualizarAsync(tvShow);
            if (resultado == Resultado.NoExiste) return NotFound();
            if (resultado == Resultado.Conflicto) return TituloRepetido(tvShow);

            TempData["Mensaje"] = $"Se actualizó \"{tvShow.Title}\".";
            return RedirectToAction(nameof(Details), new { id });
        }

        return View(tvShow);
    }

    // GET: TvShow/Delete/5
    [Authorize(Policy = Permisos.Administrar)]
    public async Task<IActionResult> Delete(long? id)
    {
        if (id == null) return NotFound();

        var tvShow = await _context.TvShows
            .Include(x => x.Seasons.OrderBy(s => s.SeasonNumber).ThenBy(s => s.Id))
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return tvShow == null ? NotFound() : View(tvShow);
    }

    // POST: TvShow/Delete/5
    [Authorize(Policy = Permisos.Administrar)]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var tvShow = await _servicio.EliminarAsync(id);
        if (tvShow == null) return NotFound();

        TempData["Mensaje"] = $"Se eliminó \"{tvShow.Title}\".";
        return RedirectToAction(nameof(Index));
    }

    // El titulo de la serie es unico en la BD: si se repite se responde 409
    private ViewResult TituloRepetido(TvShow tvShow)
    {
        ModelState.AddModelError(nameof(TvShow.Title),
            "Ya existe una serie con ese título (puede estar entre las eliminadas).");
        Response.StatusCode = StatusCodes.Status409Conflict;
        return View(tvShow);
    }
}

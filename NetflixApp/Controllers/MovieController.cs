using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetflixApp.Data;
using NetflixApp.Models;
using NetflixApp.Seguridad;
using NetflixApp.Servicios;

namespace NetflixApp.Controllers;

[Authorize]
public class MovieController : Controller
{
    private const int PorPagina = 50;
    private readonly NetflixContext _context;
    private readonly IContenidoServicio<Movie> _servicio;

    public MovieController(NetflixContext context, IContenidoServicio<Movie> servicio)
    {
        _context = context;
        _servicio = servicio;
    }

    // GET: Movie?buscar=texto&pagina=1
    public async Task<IActionResult> Index(string? buscar, int pagina = 1)
    {
        IQueryable<Movie> consulta = _context.Movies.AsNoTracking();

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

    // GET: Movie/Details/5
    public async Task<IActionResult> Details(long? id)
    {
        if (id == null) return NotFound();

        var movie = await _context.Movies
            .Include(x => x.ViewSummaries)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return movie == null ? NotFound() : View(movie);
    }

    // GET: Movie/Create
    [Authorize(Policy = Permisos.Administrar)]
    public IActionResult Create() => View();

    // POST: Movie/Create
    [Authorize(Policy = Permisos.Administrar)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,OriginalTitle,ReleaseDate,Runtime,Locale,AvailableGlobally")] Movie movie)
    {
        if (ModelState.IsValid)
        {
            await _servicio.CrearAsync(movie);

            TempData["Mensaje"] = $"Se creó \"{movie.Title}\".";
            return RedirectToAction(nameof(Details), new { id = movie.Id });
        }

        return View(movie);
    }

    // GET: Movie/Edit/5
    [Authorize(Policy = Permisos.Administrar)]
    public async Task<IActionResult> Edit(long? id)
    {
        if (id == null) return NotFound();

        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return NotFound();

        return View(movie);
    }

    // POST: Movie/Edit/5
    [Authorize(Policy = Permisos.Administrar)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, [Bind("Id,Title,OriginalTitle,ReleaseDate,Runtime,Locale,AvailableGlobally")] Movie movie)
    {
        if (id != movie.Id) return NotFound();

        if (ModelState.IsValid)
        {
            if (await _servicio.ActualizarAsync(movie) == Resultado.NoExiste) return NotFound();

            TempData["Mensaje"] = $"Se actualizó \"{movie.Title}\".";
            return RedirectToAction(nameof(Details), new { id });
        }

        return View(movie);
    }

    // GET: Movie/Delete/5
    [Authorize(Policy = Permisos.Administrar)]
    public async Task<IActionResult> Delete(long? id)
    {
        if (id == null) return NotFound();

        var movie = await _context.Movies
            .Include(x => x.ViewSummaries)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return movie == null ? NotFound() : View(movie);
    }

    // POST: Movie/Delete/5
    [Authorize(Policy = Permisos.Administrar)]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var movie = await _servicio.EliminarAsync(id);
        if (movie == null) return NotFound();

        TempData["Mensaje"] = $"Se eliminó \"{movie.Title}\".";
        return RedirectToAction(nameof(Index));
    }
}

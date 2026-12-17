using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetflixApp.Data;
using NetflixApp.Models;

namespace NetflixApp.Controllers;

public class HomeController : Controller
{
    private readonly NetflixContext _context;

    public HomeController(NetflixContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var semanales = _context.ViewSummaries.AsNoTracking().Where(v => v.Duration == "WEEKLY");

        // Ultima semana con datos en view_summary
        var semana = await semanales.MaxAsync(v => (DateOnly?)v.EndDate);
        var ultima = semanales.Where(v => v.EndDate == semana);

        return View(new InicioViewModel
        {
            TotalPeliculas = await _context.Movies.CountAsync(),
            TotalSeries = await _context.TvShows.CountAsync(),
            TotalTemporadas = await _context.Seasons.CountAsync(),
            SemanaFin = semana,
            TopPeliculas = await ultima
                .Where(v => v.Movie != null)
                .Include(v => v.Movie)
                .OrderByDescending(v => v.Views)
                .Take(10)
                .ToListAsync(),
            TopSeries = await ultima
                .Where(v => v.Season != null && v.Season.TvShow != null)
                .Include(v => v.Season!.TvShow)
                .OrderByDescending(v => v.Views)
                .Take(10)
                .ToListAsync(),
            Estrenos = await _context.Movies.AsNoTracking()
                .Where(m => m.ReleaseDate != null)
                .OrderByDescending(m => m.ReleaseDate).ThenBy(m => m.Title)
                .Take(12)
                .ToListAsync()
        });
    }

    [Authorize]
    public async Task<IActionResult> Buscar(string? q)
    {
        var modelo = new BusquedaViewModel { Texto = q?.Trim() ?? "" };

        if (modelo.Texto != "")
        {
            var patron = $"%{modelo.Texto}%";
            modelo.Peliculas = await _context.Movies.AsNoTracking()
                .Where(m => EF.Functions.ILike(m.Title, patron))
                .OrderBy(m => m.Title).Take(24).ToListAsync();
            modelo.Series = await _context.TvShows.AsNoTracking()
                .Where(t => EF.Functions.ILike(t.Title, patron))
                .OrderBy(t => t.Title).Take(24).ToListAsync();
        }

        return View(modelo);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetflixApp.Models;
using NetflixApp.Seguridad;
using NetflixApp.Servicios;

namespace NetflixApp.Controllers;

[Authorize(Policy = Permisos.Administrar)]
public class RegistroSerieController : Controller
{
    private readonly IRegistroSerieServicio _servicio;
    private readonly IWebHostEnvironment _entorno;

    public RegistroSerieController(IRegistroSerieServicio servicio, IWebHostEnvironment entorno)
    {
        _servicio = servicio;
        _entorno = entorno;
    }

    public IActionResult Create() => View(new RegistroSerieEntrada());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RegistroSerieEntrada entrada)
    {
        if (!ModelState.IsValid) return View(entrada);

        var serie = new TvShow { Title = entrada.TituloSerie, ReleaseDate = entrada.FechaEstreno };
        var temporada = new Season
        {
            Title = entrada.TituloTemporada,
            SeasonNumber = 1,
            ReleaseDate = entrada.FechaEstreno,
            Runtime = entrada.Duracion
        };

        // El fallo provocado solo existe en desarrollo, para demostrar el ROLLBACK
        var resultado = await _servicio.RegistrarAsync(
            serie, temporada, entrada.ProvocarFallo && _entorno.IsDevelopment());

        if (resultado.Error != null)
        {
            ViewBag.Error = resultado.Error;
            Response.StatusCode = StatusCodes.Status409Conflict;
            return View(entrada);
        }

        TempData["Mensaje"] = $"COMMIT: se guardaron la serie \"{serie.Title}\" y su primera temporada.";
        return RedirectToAction("Details", "TvShow", new { id = resultado.SerieId });
    }
}

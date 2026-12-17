using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetflixApp.Eventos;
using NetflixApp.Seguridad;

namespace NetflixApp.Controllers;

[Authorize(Policy = Permisos.Administrar)]
public class ActividadController : Controller
{
    private readonly ObservadorActividad _actividad;

    public ActividadController(ObservadorActividad actividad)
    {
        _actividad = actividad;
    }

    public IActionResult Index() => View(_actividad.Recientes);
}

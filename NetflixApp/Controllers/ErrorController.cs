using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NetflixApp.Errores;
using NetflixApp.Models;

namespace NetflixApp.Controllers;

// Pagina de error de la interfaz web. La API responde con problem+json.
[IgnoreAntiforgeryToken]
public class ErrorController : Controller
{
    [Route("/error")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Index(int codigo = 404)
    {
        var excepcion = HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error;

        // Si alguien abre /error a mano, el codigo de la URL no se toma en cuenta
        if (HttpContext.Features.Get<IStatusCodeReExecuteFeature>() == null) codigo = 404;

        var error = excepcion != null ? RespuestaError.Desde(excepcion) : RespuestaError.Desde(codigo);

        Response.StatusCode = error.Codigo;
        return View("Error", new ErrorViewModel
        {
            Codigo = error.Codigo,
            Titulo = error.Titulo,
            Detalle = error.Detalle,
            RequestId = HttpContext.TraceIdentifier
        });
    }
}

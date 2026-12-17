using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetflixApp.Data;

namespace NetflixApp.Controllers.Api;

// Solo en desarrollo: el mismo fallo interno de DiagnosticoController, pero desde la API
[ApiController]
[Route("api/fallo")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class FalloController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Provocar(
        [FromServices] NetflixContext contexto, [FromServices] IWebHostEnvironment entorno)
    {
        if (!entorno.IsDevelopment()) return NotFound();

        await contexto.Database.ExecuteSqlRawAsync("SELECT * FROM tabla_inexistente");
        return Ok();
    }
}

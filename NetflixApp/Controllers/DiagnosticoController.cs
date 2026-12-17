using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetflixApp.Data;
using NetflixApp.Seguridad;

namespace NetflixApp.Controllers;

// Solo en desarrollo: provoca cada error para comprobar como responde la aplicacion
[Authorize]
public class DiagnosticoController : Controller
{
    private readonly NetflixContext _context;
    private readonly IWebHostEnvironment _entorno;

    public DiagnosticoController(NetflixContext context, IWebHostEnvironment entorno)
    {
        _context = context;
        _entorno = entorno;
    }

    public IActionResult Index() =>
        _entorno.IsDevelopment() && User.HasClaim(Proveedores.Claim, Proveedores.Auth0) ? View() : NotFound();

    // Fallo interno real: la base rechaza una consulta a una tabla que no existe
    [Authorize(Policy = Permisos.Administrar)]
    public async Task<IActionResult> Fallo()
    {
        if (!_entorno.IsDevelopment()) return NotFound();

        await _context.Database.ExecuteSqlRawAsync("SELECT * FROM tabla_inexistente");
        return Ok();
    }
}

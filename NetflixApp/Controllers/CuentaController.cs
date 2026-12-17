using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetflixApp.Seguridad;

namespace NetflixApp.Controllers;

public class CuentaController : Controller
{
    private readonly IWebHostEnvironment _entorno;
    private readonly IAuthenticationSchemeProvider _esquemas;

    public CuentaController(IWebHostEnvironment entorno, IAuthenticationSchemeProvider esquemas)
    {
        _entorno = entorno;
        _esquemas = esquemas;
    }

    public async Task<IActionResult> Login(string? returnUrl, bool error = false)
    {
        if (User.Identity?.IsAuthenticated == true) return LocalRedirect(Destino(returnUrl));

        ViewBag.ReturnUrl = returnUrl;
        ViewBag.Error = error;
        return View(await ProveedoresActivosAsync());
    }

    // Envia al usuario al proveedor elegido
    public async Task<IActionResult> Entrar(string proveedor, string? returnUrl)
    {
        if (!(await ProveedoresActivosAsync()).Contains(proveedor)) return NotFound();

        return Challenge(new AuthenticationProperties { RedirectUri = Destino(returnUrl) }, proveedor);
    }

    // Cierra la sesion local; si se entro con Auth0, tambien la de Auth0
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Salir()
    {
        var propiedades = new AuthenticationProperties { RedirectUri = "/" };

        return EntroConAuth0
            ? SignOut(propiedades, CookieAuthenticationDefaults.AuthenticationScheme, Proveedores.Auth0)
            : SignOut(propiedades, CookieAuthenticationDefaults.AuthenticationScheme);
    }

    [Authorize]
    public IActionResult Perfil()
    {
        ViewBag.MostrarToken = _entorno.IsDevelopment() && EntroConAuth0;
        return View();
    }

    // Solo en desarrollo: entrega al usuario su propio JWT de Auth0 para probar la API en Postman
    [Authorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Token()
    {
        var token = await HttpContext.GetTokenAsync("access_token");
        return _entorno.IsDevelopment() && token != null ? Content(token) : NotFound();
    }

    // Solo en desarrollo: llama a la API con el JWT de la sesion y muestra el codigo HTTP recibido
    [Authorize]
    public IActionResult Pruebas() =>
        _entorno.IsDevelopment() && EntroConAuth0 ? View() : NotFound();

    public IActionResult AccesoDenegado()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    private bool EntroConAuth0 => User.HasClaim(Proveedores.Claim, Proveedores.Auth0);

    // Los que tienen claves en el .env (la cookie y el JWT no tienen nombre visible)
    private async Task<List<string>> ProveedoresActivosAsync() =>
        (await _esquemas.GetAllSchemesAsync())
            .Where(e => !string.IsNullOrEmpty(e.DisplayName))
            .Select(e => e.Name)
            .ToList();

    private string Destino(string? returnUrl) =>
        Url.IsLocalUrl(returnUrl) ? returnUrl! : "/";
}

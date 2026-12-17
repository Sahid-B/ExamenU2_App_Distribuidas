using System.Linq.Expressions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetflixApp.Data;
using NetflixApp.Models;
using NetflixApp.Seguridad;
using NetflixApp.Servicios;

namespace NetflixApp.Controllers.Api;

// CRUD comun de la API. Consultar exige un JWT valido; modificar exige ademas manage:content.
[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public abstract class ContenidoApiController<TEntidad, TEntrada, TSalida> : ControllerBase
    where TEntidad : class, IContenido, new()
    where TEntrada : ContenidoEntrada
{
    private const int PorPagina = 50;
    private readonly IContenidoServicio<TEntidad> _servicio;
    protected readonly NetflixContext Contexto;

    protected ContenidoApiController(NetflixContext contexto, IContenidoServicio<TEntidad> servicio)
    {
        Contexto = contexto;
        _servicio = servicio;
    }

    protected abstract Expression<Func<TEntidad, TSalida>> Proyeccion { get; }

    protected abstract void Copiar(TEntrada entrada, TEntidad entidad);

    // Cada recurso puede agregar errores a ModelState
    protected virtual Task ValidarAsync(TEntrada entrada) => Task.CompletedTask;

    [HttpGet]
    public async Task<IActionResult> Listar(string? buscar, int pagina = 1)
    {
        var consulta = Contexto.Set<TEntidad>().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var patron = $"%{buscar.Trim()}%";
            consulta = consulta.Where(x => EF.Functions.ILike(x.Title, patron));
        }

        var total = await consulta.CountAsync();
        pagina = Math.Clamp(pagina, 1, Math.Max(1, (total + PorPagina - 1) / PorPagina));

        var elementos = await consulta
            .OrderBy(x => x.Title).ThenBy(x => x.Id)
            .Skip((pagina - 1) * PorPagina).Take(PorPagina)
            .Select(Proyeccion)
            .ToListAsync();

        return Ok(new { total, pagina, elementos });
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> Obtener(long id)
    {
        var salida = await BuscarAsync(id);
        return salida == null ? NoExiste(id) : Ok(salida);
    }

    [HttpPost]
    [Authorize(Policy = Permisos.Administrar)]
    public async Task<IActionResult> Crear(TEntrada entrada)
    {
        await ValidarAsync(entrada);
        if (!ModelState.IsValid) return ValidationProblem();

        var entidad = new TEntidad();
        Copiar(entrada, entidad);

        return await _servicio.CrearAsync(entidad) == Resultado.Correcto
            ? CreatedAtAction(nameof(Obtener), new { id = entidad.Id }, await BuscarAsync(entidad.Id))
            : TituloRepetido();
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permisos.Administrar)]
    public async Task<IActionResult> Actualizar(long id, TEntrada entrada)
    {
        var entidad = await Contexto.Set<TEntidad>().FindAsync(id);
        if (entidad == null) return NoExiste(id);

        await ValidarAsync(entrada);
        if (!ModelState.IsValid) return ValidationProblem();

        Copiar(entrada, entidad);
        return await _servicio.ActualizarAsync(entidad) == Resultado.Correcto
            ? Ok(await BuscarAsync(id))
            : TituloRepetido();
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permisos.Administrar)]
    public async Task<IActionResult> Eliminar(long id) =>
        await _servicio.EliminarAsync(id) == null ? NoExiste(id) : NoContent();

    private Task<TSalida?> BuscarAsync(long id) =>
        Contexto.Set<TEntidad>().AsNoTracking()
            .Where(x => x.Id == id).Select(Proyeccion).FirstOrDefaultAsync();

    private ObjectResult NoExiste(long id) =>
        Problem($"No existe un registro con id {id}.", statusCode: 404, title: "No encontrado");

    private ObjectResult TituloRepetido() =>
        Problem("Ya existe un registro con ese título.", statusCode: 409, title: "Conflicto");
}

using Microsoft.EntityFrameworkCore;
using NetflixApp.Data;
using NetflixApp.Eventos;
using NetflixApp.Models;
using Npgsql;

namespace NetflixApp.Servicios;

// Unica responsabilidad: guardar los cambios del catalogo y avisar que ocurrieron (SRP).
// No sabe de HTTP ni de quien escucha los eventos.
public class ContenidoServicio<T> : IContenidoServicio<T> where T : class, IContenido
{
    private readonly NetflixContext _context;
    private readonly INotificadorContenido _notificador;
    private readonly IUsuarioActual _usuario;

    public ContenidoServicio(
        NetflixContext context, INotificadorContenido notificador, IUsuarioActual usuario)
    {
        _context = context;
        _notificador = notificador;
        _usuario = usuario;
    }

    public async Task<Resultado> CrearAsync(T contenido)
    {
        _context.Add(contenido);
        return await GuardarAsync(contenido, TipoEvento.Creado);
    }

    public async Task<Resultado> ActualizarAsync(T contenido)
    {
        // El filtro global tambien excluye los registros eliminados
        if (!await _context.Set<T>().AnyAsync(x => x.Id == contenido.Id)) return Resultado.NoExiste;

        _context.Update(contenido);
        return await GuardarAsync(contenido, TipoEvento.Editado);
    }

    public async Task<T?> EliminarAsync(long id)
    {
        var contenido = await _context.Set<T>().FindAsync(id);
        if (contenido == null) return null;

        // NetflixContext.Reglas convierte este Remove en un borrado logico
        _context.Remove(contenido);
        await GuardarAsync(contenido, TipoEvento.Eliminado);
        return contenido;
    }

    private async Task<Resultado> GuardarAsync(T contenido, TipoEvento tipo)
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
                                           { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return Resultado.Conflicto;
        }

        // Solo se notifica lo que de verdad quedo guardado
        await _notificador.NotificarAsync(new EventoContenido(
            tipo, typeof(T).Name, contenido.Id, contenido.Title, _usuario.Nombre, DateTime.UtcNow));

        return Resultado.Correcto;
    }
}

using System.Data;
using Microsoft.EntityFrameworkCore;
using NetflixApp.Data;
using NetflixApp.Eventos;
using NetflixApp.Models;
using Npgsql;

namespace NetflixApp.Servicios;

// Registra una serie y su primera temporada: se guardan las dos o ninguna
public class RegistroSerieServicio : IRegistroSerieServicio
{
    private const long SerieInexistente = -1;

    private readonly NetflixContext _context;
    private readonly INotificadorContenido _notificador;
    private readonly IUsuarioActual _usuario;
    private readonly ILogger<RegistroSerieServicio> _logger;

    public RegistroSerieServicio(NetflixContext context, INotificadorContenido notificador,
        IUsuarioActual usuario, ILogger<RegistroSerieServicio> logger)
    {
        _context = context;
        _notificador = notificador;
        _usuario = usuario;
        _logger = logger;
    }

    public async Task<ResultadoRegistro> RegistrarAsync(
        TvShow serie, Season temporada, bool provocarFallo)
    {
        // Si algo falla se revierte todo, asi que no hacen falta puntos de guardado parciales
        _context.Database.AutoSavepointsEnabled = false;

        await using var transaccion =
            await _context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        try
        {
            // Operacion 1: INSERT en tv_show
            _context.Add(serie);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Transacción: serie {Id} insertada, sin confirmar", serie.Id);

            // Operacion 2: INSERT en season. Con una serie inexistente, la llave foranea lo rechaza
            temporada.TvShowId = provocarFallo ? SerieInexistente : serie.Id;
            _context.Add(temporada);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Transacción: temporada {Id} insertada, sin confirmar", temporada.Id);

            await transaccion.CommitAsync();
            _logger.LogInformation("Transacción: COMMIT de la serie {Id}", serie.Id);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException)
        {
            await transaccion.RollbackAsync();
            _context.ChangeTracker.Clear();

            var error = (PostgresException)ex.InnerException;
            _logger.LogWarning("Transacción: ROLLBACK por el error {SqlState} en {Restriccion}",
                error.SqlState, error.ConstraintName);

            return new ResultadoRegistro(0, error.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation => "Ya existe una serie con ese título.",
                PostgresErrorCodes.ForeignKeyViolation => "La temporada apuntaba a una serie que no existe.",
                _ => "La base de datos rechazó la operación."
            });
        }

        // Los observadores se enteran solo despues del COMMIT
        await NotificarAsync(serie);
        await NotificarAsync(temporada);
        return new ResultadoRegistro(serie.Id, null);
    }

    private Task NotificarAsync(IContenido contenido) =>
        _notificador.NotificarAsync(new EventoContenido(TipoEvento.Creado,
            contenido.GetType().Name, contenido.Id, contenido.Title, _usuario.Nombre, DateTime.UtcNow));
}

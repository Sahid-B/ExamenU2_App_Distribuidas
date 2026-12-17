using Microsoft.EntityFrameworkCore;
using NetflixApp.Models;

namespace NetflixApp.Data;

// Reglas propias, separadas del archivo que genera el scaffold:
//  - borrado logico (is_deleted) para no romper las llaves foraneas
//  - fechas de auditoria en UTC, que es lo que exige timestamptz
public partial class NetflixContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>().HasQueryFilter(m => !m.IsDeleted);
        modelBuilder.Entity<TvShow>().HasQueryFilter(t => !t.IsDeleted);

        // Al eliminar una serie tambien dejan de verse sus temporadas
        modelBuilder.Entity<Season>().HasQueryFilter(s =>
            !s.IsDeleted && (s.TvShowId == null || !s.TvShow!.IsDeleted));
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        AplicarReglas();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        AplicarReglas();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void AplicarReglas()
    {
        var ahora = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries().ToList())
        {
            var tieneBorrado = entry.Metadata.FindProperty("IsDeleted") != null;

            if (entry.State == EntityState.Deleted && tieneBorrado)
            {
                entry.State = EntityState.Unchanged;
                entry.Property("IsDeleted").CurrentValue = true;
                entry.Property("ModifiedDate").CurrentValue = ahora;
            }
            else if (entry.State == EntityState.Added)
            {
                entry.Property("CreatedDate").CurrentValue = ahora;
                entry.Property("ModifiedDate").CurrentValue = ahora;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property("ModifiedDate").CurrentValue = ahora;
                entry.Property("CreatedDate").IsModified = false;
                if (tieneBorrado) entry.Property("IsDeleted").IsModified = false;
            }
        }
    }
}

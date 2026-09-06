using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Infrastructure.Persistence;

/// <summary>
/// Stamps every entity's <c>CreatedAt</c> / <c>UpdatedAt</c> in UTC, in one place, instead of
/// relying on SQL Server's server-local <c>getdate()</c> column default for <c>CreatedAt</c>
/// (while every <c>UpdatedAt</c> is set from application code with <see cref="DateTime.UtcNow"/>).
/// Left unmanaged, the two columns ended up in different timezones on the same row. A value set
/// here always overrides the SQL default, because EF only falls back to a store default when the
/// property is left at its CLR default - <see cref="DateTime.UtcNow"/> never is.
/// </summary>
public partial class FilmMakerDbContext
{
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        StampAuditTimestampsUtc();

        return base.SaveChangesAsync(cancellationToken);
    }

    private void StampAuditTimestampsUtc()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added && entry.Metadata.FindProperty("CreatedAt") is not null)
            {
                entry.Property("CreatedAt").CurrentValue = now;
            }
            else if (entry.State == EntityState.Modified && entry.Metadata.FindProperty("UpdatedAt") is not null)
            {
                entry.Property("UpdatedAt").CurrentValue = now;
            }
        }
    }
}

using FilmMaker.Application.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.Common;

internal static class PublicLocation
{
    public sealed record Info(long Id, string Name, long OwnerUserId);

    /// <summary>
    /// Resolves an active, public location and its owner's user id. Returns <c>null</c> when the
    /// location is missing, archived, or not public - the caller turns that into a validation error.
    /// </summary>
    public static async Task<Info?> ResolveAsync(
        IFilmMakerDbContext context,
        long locationId,
        CancellationToken cancellationToken)
    {
        return await context.Locations
            .AsNoTracking()
            .Where(location => location.Id == locationId && location.IsActive && location.IsThisLocationPublic)
            .Select(location => new Info(location.Id, location.Name, location.LocationOwner.UserId))
            .FirstOrDefaultAsync(cancellationToken);
    }
}

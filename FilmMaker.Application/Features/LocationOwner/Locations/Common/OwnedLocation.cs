using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.Locations.Common;

internal static class OwnedLocation
{
    /// <summary>
    /// Loads a tracked <see cref="Location"/> by id and confirms it belongs to <paramref name="ownerId"/>.
    /// A missing location and a location owned by someone else both return the same <c>NotFound</c>, so
    /// ownership is never disclosed. The <c>IsActive</c> state is not filtered - the caller decides
    /// whether an archived location is acceptable for its operation.
    /// </summary>
    public static async Task<ApplicationResult<Location>> LoadAsync(
        IFilmMakerDbContext context,
        long locationId,
        long ownerId,
        CancellationToken cancellationToken,
        bool includeMedia = false)
    {
        IQueryable<Location> query = context.Locations;

        if (includeMedia)
        {
            query = query.Include(location => location.LocationMedia);
        }

        var location = await query
            .FirstOrDefaultAsync(location => location.Id == locationId, cancellationToken);

        if (location is null || location.LocationOwnerId != ownerId)
        {
            return ApplicationResult<Location>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Location was not found."));
        }

        return ApplicationResult<Location>.Success(location);
    }
}

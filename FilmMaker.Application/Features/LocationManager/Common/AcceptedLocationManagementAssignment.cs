using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Common;

/// <summary>
/// Authorization gate for every "on behalf of the location owner" action (Phase 7 Stage 3). A
/// manager may act on a location only through an <see cref="LocationManagementStatuses.Accepted"/>,
/// still-active <c>LocationManagementAssignment</c> whose location is also still active.
/// </summary>
internal static class AcceptedLocationManagementAssignment
{
    public sealed record Info(long AssignmentId, long LocationId);

    public static async Task<ApplicationResult<Info>> LoadForManagerAsync(
        IFilmMakerDbContext context,
        long locationManagerId,
        long locationId,
        CancellationToken cancellationToken)
    {
        var info = await context.LocationManagementAssignments
            .AsNoTracking()
            .Where(assignment => assignment.LocationId == locationId
                && assignment.LocationManagerId == locationManagerId
                && assignment.IsActive
                && assignment.Status == LocationManagementStatuses.Accepted
                && assignment.Location.IsActive)
            .Select(assignment => new Info(assignment.Id, assignment.LocationId))
            .FirstOrDefaultAsync(cancellationToken);

        return info is null
            ? ApplicationResult<Info>.Failure(new ApplicationError(ApplicationErrorType.Forbidden,
                "You need an accepted management assignment for this location to act on it."))
            : ApplicationResult<Info>.Success(info);
    }
}

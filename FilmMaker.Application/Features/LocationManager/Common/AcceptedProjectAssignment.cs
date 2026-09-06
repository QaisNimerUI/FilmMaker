using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Common;

/// <summary>
/// Authorization gate for every "on behalf of the project" location-manager action. A location
/// manager may act on a project only through an <see cref="ProjectAssignmentStatuses.Accepted"/>,
/// still-active <c>ProjectLocationManagerAssignment</c>. The returned <see cref="Info.AssignmentId"/>
/// is what must be stamped on any booking / visit / service request the manager creates.
/// </summary>
internal static class AcceptedProjectAssignment
{
    public sealed record Info(long AssignmentId, long ProjectId, long ProductionCompanyId);

    public static async Task<ApplicationResult<Info>> LoadForManagerAsync(
        IFilmMakerDbContext context,
        long locationManagerId,
        long projectId,
        CancellationToken cancellationToken)
    {
        var info = await context.ProjectLocationManagerAssignments
            .AsNoTracking()
            .Where(assignment => assignment.ProjectId == projectId
                && assignment.LocationManagerId == locationManagerId
                && assignment.IsActive
                && assignment.Status == ProjectAssignmentStatuses.Accepted
                && assignment.Project.IsActive)
            .Select(assignment => new Info(
                assignment.Id,
                assignment.ProjectId,
                assignment.AssignedByProductionCompanyId))
            .FirstOrDefaultAsync(cancellationToken);

        return info is null
            ? ApplicationResult<Info>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Forbidden,
                    "You need an accepted assignment for this project to act on it."))
            : ApplicationResult<Info>.Success(info);
    }
}

using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Assignments.Common;
using FilmMaker.Application.Features.LocationManager.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Assignments.GetMine;

public sealed class GetMyAssignmentsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyAssignmentsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<LocationManagerAssignmentSummaryResponse>>> ExecuteAsync(
        string? status,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<LocationManagerAssignmentSummaryResponse>>.Failure(managerResult.Errors.ToArray());
        }

        if (status is not null && !ProjectAssignmentStatuses.IsKnown(status))
        {
            return ApplicationResult<IReadOnlyList<LocationManagerAssignmentSummaryResponse>>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    $"Status must be one of: {string.Join(", ", ProjectAssignmentStatuses.All)}.",
                    "status"));
        }

        var managerId = managerResult.Value!.Id;

        var query = _context.ProjectLocationManagerAssignments
            .AsNoTracking()
            .Where(assignment => assignment.LocationManagerId == managerId && assignment.IsActive);

        if (status is not null)
        {
            query = query.Where(assignment => assignment.Status == status);
        }

        var assignments = await query
            .OrderByDescending(assignment => assignment.AssignedAt)
            .Select(LocationManagerAssignmentProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<LocationManagerAssignmentSummaryResponse>>.Success(assignments);
    }
}

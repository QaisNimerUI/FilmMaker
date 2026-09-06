using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.ManagementRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.ManagementRequests.GetMine;

/// <summary>Every active management request the current manager has sent, newest first.</summary>
public sealed class GetMyManagementRequestsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyManagementRequestsUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<ManagementRequestSummaryResponse>>> ExecuteAsync(
        string? status,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<ManagementRequestSummaryResponse>>.Failure(managerResult.Errors.ToArray());
        }

        if (status is not null && !LocationManagementStatuses.IsKnown(status))
        {
            return ApplicationResult<IReadOnlyList<ManagementRequestSummaryResponse>>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    $"Status must be one of: {string.Join(", ", LocationManagementStatuses.All)}.",
                    "status"));
        }

        var query = _context.LocationManagementAssignments
            .AsNoTracking()
            .Where(assignment => assignment.LocationManagerId == managerResult.Value!.Id && assignment.IsActive);

        if (status is not null)
        {
            query = query.Where(assignment => assignment.Status == status);
        }

        var requests = await query
            .OrderByDescending(assignment => assignment.RequestedAt)
            .Select(ManagementRequestProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<ManagementRequestSummaryResponse>>.Success(requests);
    }
}

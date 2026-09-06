using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.ProductionCompany.VisitRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.VisitRequests.GetForProject;

/// <summary>
/// All active visit requests for a project the current manager is assigned to, whoever created them.
/// </summary>
public sealed class GetProjectVisitRequestsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetProjectVisitRequestsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<VisitRequestSummaryResponse>>> ExecuteAsync(
        long projectId,
        string? status,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<VisitRequestSummaryResponse>>.Failure(managerResult.Errors.ToArray());
        }

        if (status is not null && !VisitRequestStatuses.IsKnown(status))
        {
            return ApplicationResult<IReadOnlyList<VisitRequestSummaryResponse>>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    $"Status must be one of: {string.Join(", ", VisitRequestStatuses.All)}.",
                    "status"));
        }

        var assignmentResult = await AcceptedProjectAssignment.LoadForManagerAsync(
            _context, managerResult.Value!.Id, projectId, cancellationToken);

        if (!assignmentResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<VisitRequestSummaryResponse>>.Failure(assignmentResult.Errors.ToArray());
        }

        var query = _context.VisitRequests
            .AsNoTracking()
            .Where(request => request.ProjectId == projectId && request.IsActive);

        if (status is not null)
        {
            query = query.Where(request => request.Status == status);
        }

        var requests = await query
            .OrderByDescending(request => request.CreatedAt)
            .Select(VisitRequestProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<VisitRequestSummaryResponse>>.Success(requests);
    }
}

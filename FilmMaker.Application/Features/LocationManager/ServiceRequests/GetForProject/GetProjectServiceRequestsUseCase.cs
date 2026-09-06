using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.ProductionCompany.ServiceRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.ServiceRequests.GetForProject;

/// <summary>
/// All active service requests for a project the current manager is assigned to, whoever created them.
/// </summary>
public sealed class GetProjectServiceRequestsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetProjectServiceRequestsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<ServiceRequestSummaryResponse>>> ExecuteAsync(
        long projectId,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<ServiceRequestSummaryResponse>>.Failure(managerResult.Errors.ToArray());
        }

        var assignmentResult = await AcceptedProjectAssignment.LoadForManagerAsync(
            _context, managerResult.Value!.Id, projectId, cancellationToken);

        if (!assignmentResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<ServiceRequestSummaryResponse>>.Failure(assignmentResult.Errors.ToArray());
        }

        var requests = await _context.ServiceRequests
            .AsNoTracking()
            .Where(request => request.ProjectId == projectId && request.IsActive)
            .OrderByDescending(request => request.CreatedAt)
            .Select(ServiceRequestProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<ServiceRequestSummaryResponse>>.Success(requests);
    }
}

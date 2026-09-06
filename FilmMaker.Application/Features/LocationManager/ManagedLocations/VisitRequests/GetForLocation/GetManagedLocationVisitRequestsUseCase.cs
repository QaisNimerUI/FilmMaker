using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationOwner.VisitRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.ManagedLocations.VisitRequests.GetForLocation;

/// <summary>Every visit request for a location the current manager is accepted to manage, newest first.</summary>
public sealed class GetManagedLocationVisitRequestsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetManagedLocationVisitRequestsUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<OwnerVisitRequestSummaryResponse>>> ExecuteAsync(
        long locationId,
        string? status,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<OwnerVisitRequestSummaryResponse>>.Failure(managerResult.Errors.ToArray());
        }

        if (status is not null && !VisitRequestStatuses.IsKnown(status))
        {
            return ApplicationResult<IReadOnlyList<OwnerVisitRequestSummaryResponse>>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    $"Status must be one of: {string.Join(", ", VisitRequestStatuses.All)}.",
                    "status"));
        }

        var assignmentResult = await AcceptedLocationManagementAssignment.LoadForManagerAsync(
            _context, managerResult.Value!.Id, locationId, cancellationToken);

        if (!assignmentResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<OwnerVisitRequestSummaryResponse>>.Failure(assignmentResult.Errors.ToArray());
        }

        var query = _context.VisitRequests
            .AsNoTracking()
            .Where(request => request.LocationId == locationId && request.IsActive);

        if (status is not null)
        {
            query = query.Where(request => request.Status == status);
        }

        var requests = await query
            .OrderByDescending(request => request.CreatedAt)
            .Select(OwnerVisitRequestProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<OwnerVisitRequestSummaryResponse>>.Success(requests);
    }
}

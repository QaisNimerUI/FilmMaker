using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.VisitRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.VisitRequests.GetForMyLocations;

public sealed class GetVisitRequestsForMyLocationsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetVisitRequestsForMyLocationsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<OwnerVisitRequestSummaryResponse>>> ExecuteAsync(
        string? status,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<OwnerVisitRequestSummaryResponse>>.Failure(ownerResult.Errors.ToArray());
        }

        if (status is not null && !VisitRequestStatuses.IsKnown(status))
        {
            return ApplicationResult<IReadOnlyList<OwnerVisitRequestSummaryResponse>>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    $"Status must be one of: {string.Join(", ", VisitRequestStatuses.All)}.",
                    "status"));
        }

        var ownerId = ownerResult.Value!.Id;

        var query = _context.VisitRequests
            .AsNoTracking()
            .Where(request => request.Location.LocationOwnerId == ownerId && request.IsActive);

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

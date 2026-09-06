using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.BookingRequests.Common;
using FilmMaker.Application.Features.LocationOwner.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.BookingRequests.GetForMyLocations;

public sealed class GetBookingRequestsForMyLocationsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetBookingRequestsForMyLocationsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<OwnerBookingRequestSummaryResponse>>> ExecuteAsync(
        string? status,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<OwnerBookingRequestSummaryResponse>>.Failure(ownerResult.Errors.ToArray());
        }

        if (status is not null && !BookingRequestStatuses.IsKnown(status))
        {
            return ApplicationResult<IReadOnlyList<OwnerBookingRequestSummaryResponse>>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    $"Status must be one of: {string.Join(", ", BookingRequestStatuses.All)}.",
                    "status"));
        }

        var ownerId = ownerResult.Value!.Id;

        var query = _context.BookingRequests
            .AsNoTracking()
            .Where(request => request.Location.LocationOwnerId == ownerId && request.IsActive);

        if (status is not null)
        {
            query = query.Where(request => request.Status == status);
        }

        var requests = await query
            .OrderByDescending(request => request.CreatedAt)
            .Select(OwnerBookingRequestProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<OwnerBookingRequestSummaryResponse>>.Success(requests);
    }
}

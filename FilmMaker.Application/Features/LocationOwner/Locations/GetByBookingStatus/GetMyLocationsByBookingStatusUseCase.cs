using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.Locations.GetByBookingStatus;

public enum LocationBookingFilter
{
    Booked,
    Pending,
    Rejected
}

public sealed class GetMyLocationsByBookingStatusUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyLocationsByBookingStatusUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<LocationSummaryResponse>>> ExecuteAsync(
        LocationBookingFilter filter,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<LocationSummaryResponse>>.Failure(ownerResult.Errors.ToArray());
        }

        var ownerId = ownerResult.Value!.Id;

        var query = _context.Locations
            .AsNoTracking()
            .Where(location => location.LocationOwnerId == ownerId);

        query = filter switch
        {
            LocationBookingFilter.Booked => query.Where(location => location.BookingRequests.Any(request =>
                request.IsActive
                && (request.Status == BookingRequestStatuses.Accepted
                    || request.Status == BookingRequestStatuses.Completed))),
            LocationBookingFilter.Pending => query.Where(location => location.BookingRequests.Any(request =>
                request.IsActive && request.Status == BookingRequestStatuses.Pending)),
            LocationBookingFilter.Rejected => query.Where(location => location.BookingRequests.Any(request =>
                request.IsActive && request.Status == BookingRequestStatuses.Rejected)),
            _ => query
        };

        var locations = await query
            .OrderByDescending(location => location.CreatedAt)
            .Select(LocationProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<LocationSummaryResponse>>.Success(locations);
    }
}

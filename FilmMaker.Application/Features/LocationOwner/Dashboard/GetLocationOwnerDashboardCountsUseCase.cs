using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.Dashboard;

public sealed class GetLocationOwnerDashboardCountsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetLocationOwnerDashboardCountsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<LocationOwnerDashboardCountsResponse>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<LocationOwnerDashboardCountsResponse>.Failure(ownerResult.Errors.ToArray());
        }

        var ownerId = ownerResult.Value!.Id;

        var activeLocations = await _context.Locations
            .CountAsync(location => location.LocationOwnerId == ownerId && location.IsActive, cancellationToken);

        var archivedLocations = await _context.Locations
            .CountAsync(location => location.LocationOwnerId == ownerId && !location.IsActive, cancellationToken);

        var pendingBookingRequests = await _context.BookingRequests
            .CountAsync(
                request => request.Location.LocationOwnerId == ownerId
                    && request.IsActive
                    && request.Status == BookingRequestStatuses.Pending,
                cancellationToken);

        var pendingVisitRequests = await _context.VisitRequests
            .CountAsync(
                request => request.Location.LocationOwnerId == ownerId
                    && request.IsActive
                    && request.Status == VisitRequestStatuses.Pending,
                cancellationToken);

        return ApplicationResult<LocationOwnerDashboardCountsResponse>.Success(
            new LocationOwnerDashboardCountsResponse(
                activeLocations,
                archivedLocations,
                pendingBookingRequests,
                pendingVisitRequests));
    }
}

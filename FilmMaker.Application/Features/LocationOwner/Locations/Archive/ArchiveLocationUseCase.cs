using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Common;
using FilmMaker.Application.Features.Notifications.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.Locations.Archive;

/// <summary>
/// Archives a location and closes out every request still <c>Pending</c> against it - a pending
/// booking/visit/management request is not left stranded where it could still be accepted after
/// the location is off the market.
/// </summary>
public sealed class ArchiveLocationUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public ArchiveLocationUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<LocationStateResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<LocationStateResponse>.Failure(ownerResult.Errors.ToArray());
        }

        var locationResult = await OwnedLocation.LoadAsync(_context, id, ownerResult.Value!.Id, cancellationToken);
        if (!locationResult.IsSuccess)
        {
            return ApplicationResult<LocationStateResponse>.Failure(locationResult.Errors.ToArray());
        }

        var location = locationResult.Value!;

        if (!location.IsActive)
        {
            return ApplicationResult<LocationStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Location is already archived."));
        }

        var currentUserId = _currentUserService.UserId;
        var now = DateTime.UtcNow;

        location.IsActive = false;
        location.UpdatedAt = now;
        location.UpdatedBy = currentUserId;

        var pendingBookings = await _context.BookingRequests
            .Where(request => request.LocationId == id
                && request.IsActive
                && request.Status == BookingRequestStatuses.Pending)
            .ToListAsync(cancellationToken);

        foreach (var booking in pendingBookings)
        {
            booking.Status = BookingRequestStatuses.Cancelled;
            booking.UpdatedAt = now;
            booking.UpdatedBy = currentUserId;

            NotificationWriter.Add(
                _context,
                booking.RequestedByUserId,
                NotificationTypes.BookingRequestCancelled,
                "Booking request cancelled",
                "The location is no longer available.",
                NotificationRelatedEntityTypes.BookingRequest,
                booking.Id,
                currentUserId);
        }

        var pendingVisits = await _context.VisitRequests
            .Where(request => request.LocationId == id
                && request.IsActive
                && request.Status == VisitRequestStatuses.Pending)
            .ToListAsync(cancellationToken);

        foreach (var visit in pendingVisits)
        {
            visit.Status = VisitRequestStatuses.Cancelled;
            visit.UpdatedAt = now;
            visit.UpdatedBy = currentUserId;

            NotificationWriter.Add(
                _context,
                visit.RequestedByUserId,
                NotificationTypes.VisitRequestCancelled,
                "Visit request cancelled",
                "The location is no longer available.",
                NotificationRelatedEntityTypes.VisitRequest,
                visit.Id,
                currentUserId);
        }

        var pendingManagementRequests = await _context.LocationManagementAssignments
            .Where(assignment => assignment.LocationId == id
                && assignment.IsActive
                && assignment.Status == LocationManagementStatuses.Pending)
            .ToListAsync(cancellationToken);

        foreach (var managementRequest in pendingManagementRequests)
        {
            managementRequest.Status = LocationManagementStatuses.Cancelled;
            managementRequest.UpdatedAt = now;
            managementRequest.UpdatedBy = currentUserId;

            var managerUserId = await _context.LocationManagerProfiles
                .Where(manager => manager.Id == managementRequest.LocationManagerId)
                .Select(manager => manager.UserId)
                .FirstAsync(cancellationToken);

            NotificationWriter.Add(
                _context,
                managerUserId,
                NotificationTypes.LocationManagementRequestCancelled,
                "Management request cancelled",
                "The location is no longer available.",
                NotificationRelatedEntityTypes.LocationManagementAssignment,
                managementRequest.Id,
                currentUserId);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<LocationStateResponse>.Success(
            new LocationStateResponse("Location archived successfully.", location.Id, location.IsActive));
    }
}

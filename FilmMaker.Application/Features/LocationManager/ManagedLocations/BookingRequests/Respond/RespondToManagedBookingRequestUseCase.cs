using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationOwner.BookingRequests.Common;
using FilmMaker.Application.Features.Notifications.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.ManagedLocations.BookingRequests.Respond;

public enum ManagedBookingRequestDecision
{
    Accept,
    Reject
}

/// <summary>
/// A manager with an accepted <c>LocationManagementAssignment</c> for a location responds to a
/// booking request on that location, on the owner's behalf. Mirrors
/// <c>LocationOwner.RespondToBookingRequestUseCase</c>; only the authorization source differs.
/// </summary>
public sealed class RespondToManagedBookingRequestUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public RespondToManagedBookingRequestUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<OwnerBookingRequestResponse>> ExecuteAsync(
        long locationId,
        long id,
        ManagedBookingRequestDecision decision,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<OwnerBookingRequestResponse>.Failure(managerResult.Errors.ToArray());
        }

        var assignmentResult = await AcceptedLocationManagementAssignment.LoadForManagerAsync(
            _context, managerResult.Value!.Id, locationId, cancellationToken);

        if (!assignmentResult.IsSuccess)
        {
            return ApplicationResult<OwnerBookingRequestResponse>.Failure(assignmentResult.Errors.ToArray());
        }

        var bookingRequest = await _context.BookingRequests
            .FirstOrDefaultAsync(
                request => request.Id == id && request.LocationId == locationId,
                cancellationToken);

        if (bookingRequest is null)
        {
            return ApplicationResult<OwnerBookingRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Booking request was not found."));
        }

        if (!string.Equals(bookingRequest.Status, BookingRequestStatuses.Pending, StringComparison.Ordinal))
        {
            return ApplicationResult<OwnerBookingRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This booking request has already been reviewed."));
        }

        var currentUserId = _currentUserService.UserId;
        var accepted = decision == ManagedBookingRequestDecision.Accept;

        bookingRequest.Status = accepted ? BookingRequestStatuses.Accepted : BookingRequestStatuses.Rejected;
        bookingRequest.UpdatedAt = DateTime.UtcNow;
        bookingRequest.UpdatedBy = currentUserId;

        NotificationWriter.Add(
            _context,
            bookingRequest.RequestedByUserId,
            accepted ? NotificationTypes.BookingRequestAccepted : NotificationTypes.BookingRequestRejected,
            accepted ? "Booking request accepted" : "Booking request rejected",
            accepted
                ? "The location manager accepted your booking request."
                : "The location manager rejected your booking request.",
            NotificationRelatedEntityTypes.BookingRequest,
            bookingRequest.Id,
            currentUserId);

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.BookingRequests
            .AsNoTracking()
            .Where(saved => saved.Id == bookingRequest.Id)
            .Select(OwnerBookingRequestProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<OwnerBookingRequestResponse>.Success(response);
    }
}

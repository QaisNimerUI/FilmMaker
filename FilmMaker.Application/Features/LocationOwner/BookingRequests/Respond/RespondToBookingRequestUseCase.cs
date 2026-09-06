using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.BookingRequests.Common;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.Notifications.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.BookingRequests.Respond;

public enum BookingRequestDecision
{
    Accept,
    Reject
}

public sealed class RespondToBookingRequestUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public RespondToBookingRequestUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<OwnerBookingRequestResponse>> ExecuteAsync(
        long id,
        BookingRequestDecision decision,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<OwnerBookingRequestResponse>.Failure(ownerResult.Errors.ToArray());
        }

        var ownerId = ownerResult.Value!.Id;

        var bookingRequest = await _context.BookingRequests
            .FirstOrDefaultAsync(
                request => request.Id == id && request.Location.LocationOwnerId == ownerId,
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

        var accepted = decision == BookingRequestDecision.Accept;

        if (accepted)
        {
            var locationIsActive = await _context.Locations
                .Where(location => location.Id == bookingRequest.LocationId)
                .Select(location => location.IsActive)
                .FirstAsync(cancellationToken);

            if (!locationIsActive)
            {
                return ApplicationResult<OwnerBookingRequestResponse>.Failure(
                    new ApplicationError(ApplicationErrorType.Conflict, "This location is no longer available."));
            }
        }

        var currentUserId = _currentUserService.UserId;

        bookingRequest.Status = accepted ? BookingRequestStatuses.Accepted : BookingRequestStatuses.Rejected;
        bookingRequest.UpdatedAt = DateTime.UtcNow;
        bookingRequest.UpdatedBy = currentUserId;

        NotificationWriter.Add(
            _context,
            bookingRequest.RequestedByUserId,
            accepted ? NotificationTypes.BookingRequestAccepted : NotificationTypes.BookingRequestRejected,
            accepted ? "Booking request accepted" : "Booking request rejected",
            accepted
                ? "The location owner accepted your booking request."
                : "The location owner rejected your booking request.",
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

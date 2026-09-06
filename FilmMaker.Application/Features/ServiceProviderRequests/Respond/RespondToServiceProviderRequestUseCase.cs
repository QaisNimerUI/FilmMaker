using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Notifications.Common;
using FilmMaker.Application.Features.ServiceProvider.Common;
using FilmMaker.Application.Features.ServiceProviderRequests.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProviderRequests.Respond;

/// <summary>Optional body for a reject; the reason is surfaced to the buyer.</summary>
public sealed record RejectServiceProviderRequestRequest(string? RejectionReason);

public enum ServiceProviderRequestDecision
{
    Accept,
    Reject
}

/// <summary>
/// The provider accepts or rejects a pending request. On accept a <see cref="ServiceBooking"/> is
/// created for the parent service request and every other still-pending request for that same
/// service request is auto-cancelled (state "Cancelled", not "Rejected") with a notification to
/// those providers. The "one service request -> at most one booking" rule is enforced here, at
/// accept time.
/// </summary>
public sealed class RespondToServiceProviderRequestUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public RespondToServiceProviderRequestUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ServiceProviderRequestResponse>> ExecuteAsync(
        long id,
        ServiceProviderRequestDecision decision,
        string? rejectionReason,
        CancellationToken cancellationToken)
    {
        var providerResult = await CurrentServiceProviderGuard.EnsureCurrentUserIsActiveServiceProviderAsync(
            _context, _currentUserService, cancellationToken);

        if (!providerResult.IsSuccess)
        {
            return ApplicationResult<ServiceProviderRequestResponse>.Failure(providerResult.Errors.ToArray());
        }

        var providerId = providerResult.Value!.Id;
        var currentUserId = _currentUserService.UserId;

        var providerRequest = await _context.ServiceProviderRequests
            .FirstOrDefaultAsync(
                request => request.Id == id && request.ServiceProviderId == providerId,
                cancellationToken);

        if (providerRequest is null)
        {
            return ApplicationResult<ServiceProviderRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Provider request was not found."));
        }

        if (providerRequest.Status != ServiceProviderRequestStatuses.Pending)
        {
            return ApplicationResult<ServiceProviderRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This request has already been reviewed."));
        }

        var serviceRequest = await _context.ServiceRequests
            .FirstOrDefaultAsync(request => request.Id == providerRequest.ServiceRequestId, cancellationToken);

        if (serviceRequest is null || !serviceRequest.IsActive)
        {
            return ApplicationResult<ServiceProviderRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "The underlying service request is no longer active."));
        }

        var now = DateTime.UtcNow;
        providerRequest.RespondedAt = now;
        providerRequest.UpdatedAt = now;
        providerRequest.UpdatedBy = currentUserId;

        var serviceName = await _context.Services
            .Where(service => service.Id == providerRequest.ServiceId)
            .Select(service => service.Name)
            .FirstAsync(cancellationToken);

        if (decision == ServiceProviderRequestDecision.Reject)
        {
            providerRequest.Status = ServiceProviderRequestStatuses.Rejected;
            providerRequest.RejectionReason = string.IsNullOrWhiteSpace(rejectionReason) ? null : rejectionReason.Trim();

            NotificationWriter.Add(
                _context,
                providerRequest.SentByUserId,
                NotificationTypes.ServiceProviderRequestRejected,
                "Service request rejected",
                $"Your request for \"{serviceName}\" was rejected.",
                NotificationRelatedEntityTypes.ServiceProviderRequest,
                providerRequest.Id,
                currentUserId);

            await _context.SaveChangesAsync(cancellationToken);

            return await LoadDetailAsync(providerRequest.Id, cancellationToken);
        }

        // Accept.
        var alreadyFulfilled = await _context.ServiceBookings
            .AnyAsync(booking => booking.ServiceRequestId == serviceRequest.Id && booking.IsActive, cancellationToken);

        if (alreadyFulfilled)
        {
            return ApplicationResult<ServiceProviderRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This service request has already been fulfilled by another provider."));
        }

        var service = await _context.Services
            .Where(service => service.Id == providerRequest.ServiceId)
            .Select(service => new { service.IsActive, service.StartingPrice })
            .FirstAsync(cancellationToken);

        if (!service.IsActive)
        {
            return ApplicationResult<ServiceProviderRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This service is no longer available."));
        }

        providerRequest.Status = ServiceProviderRequestStatuses.Accepted;

        var startingPrice = service.StartingPrice;

        _context.ServiceBookings.Add(new ServiceBooking
        {
            ServiceRequestId = serviceRequest.Id,
            ServiceProviderId = providerId,
            ServiceId = providerRequest.ServiceId,
            ProjectId = serviceRequest.ProjectId,
            LocationId = serviceRequest.LocationId,
            StartDate = serviceRequest.StartDate,
            EndDate = serviceRequest.EndDate,
            AgreedPrice = startingPrice,
            Status = ServiceBookingStatuses.Confirmed,
            IsActive = true,
            CreatedBy = currentUserId
        });

        var siblings = await _context.ServiceProviderRequests
            .Where(other => other.ServiceRequestId == serviceRequest.Id
                && other.Id != providerRequest.Id
                && other.IsActive
                && other.Status == ServiceProviderRequestStatuses.Pending)
            .ToListAsync(cancellationToken);

        if (siblings.Count > 0)
        {
            var siblingProviderIds = siblings.Select(sibling => sibling.ServiceProviderId).Distinct().ToList();

            var siblingProviderUserIds = await _context.ServiceProviderProfiles
                .Where(provider => siblingProviderIds.Contains(provider.Id))
                .Select(provider => new { provider.Id, provider.UserId })
                .ToListAsync(cancellationToken);

            foreach (var sibling in siblings)
            {
                sibling.Status = ServiceProviderRequestStatuses.Cancelled;
                sibling.RespondedAt = now;
                sibling.UpdatedAt = now;
                sibling.UpdatedBy = currentUserId;

                var recipientUserId = siblingProviderUserIds
                    .First(provider => provider.Id == sibling.ServiceProviderId).UserId;

                NotificationWriter.Add(
                    _context,
                    recipientUserId,
                    NotificationTypes.ServiceProviderRequestCancelled,
                    "Service request closed",
                    "This service request was fulfilled by another provider.",
                    NotificationRelatedEntityTypes.ServiceProviderRequest,
                    sibling.Id,
                    currentUserId);
            }
        }

        NotificationWriter.Add(
            _context,
            providerRequest.SentByUserId,
            NotificationTypes.ServiceProviderRequestAccepted,
            "Service request accepted",
            $"Your request for \"{serviceName}\" was accepted and a booking was created.",
            NotificationRelatedEntityTypes.ServiceProviderRequest,
            providerRequest.Id,
            currentUserId);

        await _context.SaveChangesAsync(cancellationToken);

        return await LoadDetailAsync(providerRequest.Id, cancellationToken);
    }

    private async Task<ApplicationResult<ServiceProviderRequestResponse>> LoadDetailAsync(
        long providerRequestId,
        CancellationToken cancellationToken)
    {
        var response = await _context.ServiceProviderRequests
            .AsNoTracking()
            .Where(request => request.Id == providerRequestId)
            .Select(ServiceProviderRequestProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ServiceProviderRequestResponse>.Success(response);
    }
}

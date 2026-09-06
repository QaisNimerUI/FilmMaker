using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Notifications.Common;
using FilmMaker.Application.Features.ServiceProviderRequests.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProviderRequests.Send;

public sealed record SendServiceProviderRequestRequest(long ServiceProviderId, long ServiceId);

/// <summary>
/// The buyer (production company or location manager) picks a provider + one of their services and
/// sends a request for one of the buyer's own service requests. Shared by both buyer roles - the
/// check is "did you create this service request", which is role-agnostic.
/// </summary>
public sealed class SendServiceProviderRequestUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public SendServiceProviderRequestUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ServiceProviderRequestResponse>> ExecuteAsync(
        long serviceRequestId,
        SendServiceProviderRequestRequest request,
        CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;

        var serviceRequestResult = await OwnedServiceRequest.LoadAsync(
            _context, serviceRequestId, currentUserId, cancellationToken);

        if (!serviceRequestResult.IsSuccess)
        {
            return ApplicationResult<ServiceProviderRequestResponse>.Failure(serviceRequestResult.Errors.ToArray());
        }

        if (!serviceRequestResult.Value!.IsActive)
        {
            return ApplicationResult<ServiceProviderRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This service request is cancelled."));
        }

        var alreadyFulfilled = await _context.ServiceBookings
            .AnyAsync(booking => booking.ServiceRequestId == serviceRequestId && booking.IsActive, cancellationToken);

        if (alreadyFulfilled)
        {
            return ApplicationResult<ServiceProviderRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This service request has already been fulfilled by a provider."));
        }

        var providerActive = await _context.ServiceProviderProfiles
            .AnyAsync(provider => provider.Id == request.ServiceProviderId && provider.IsActive, cancellationToken);

        if (!providerActive)
        {
            return ApplicationResult<ServiceProviderRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Service provider was not found or is inactive.", "serviceProviderId"));
        }

        var service = await _context.Services
            .AsNoTracking()
            .Where(service => service.Id == request.ServiceId
                && service.IsActive
                && service.ServiceProviderId == request.ServiceProviderId)
            .Select(service => new { service.Name })
            .FirstOrDefaultAsync(cancellationToken);

        if (service is null)
        {
            return ApplicationResult<ServiceProviderRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Service was not found, is inactive, or does not belong to that provider.", "serviceId"));
        }

        var hasPendingDuplicate = await _context.ServiceProviderRequests
            .AnyAsync(
                existing => existing.ServiceRequestId == serviceRequestId
                    && existing.ServiceProviderId == request.ServiceProviderId
                    && existing.IsActive
                    && existing.Status == ServiceProviderRequestStatuses.Pending,
                cancellationToken);

        if (hasPendingDuplicate)
        {
            return ApplicationResult<ServiceProviderRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "You already have a pending request to this provider for this service request."));
        }

        var providerRequest = new ServiceProviderRequest
        {
            ServiceRequestId = serviceRequestId,
            ServiceProviderId = request.ServiceProviderId,
            ServiceId = request.ServiceId,
            SentByUserId = currentUserId,
            SentByRole = _currentUserService.Role ?? string.Empty,
            Status = ServiceProviderRequestStatuses.Pending,
            SentAt = DateTime.UtcNow,
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.ServiceProviderRequests.Add(providerRequest);
        await _context.SaveChangesAsync(cancellationToken);

        var providerUserId = await _context.ServiceProviderProfiles
            .Where(provider => provider.Id == request.ServiceProviderId)
            .Select(provider => provider.UserId)
            .FirstAsync(cancellationToken);

        NotificationWriter.Add(
            _context,
            providerUserId,
            NotificationTypes.ServiceProviderRequestCreated,
            "New service request",
            $"You have a new request for \"{service.Name}\".",
            NotificationRelatedEntityTypes.ServiceProviderRequest,
            providerRequest.Id,
            currentUserId);

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.ServiceProviderRequests
            .AsNoTracking()
            .Where(saved => saved.Id == providerRequest.Id)
            .Select(ServiceProviderRequestProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ServiceProviderRequestResponse>.Success(response);
    }
}

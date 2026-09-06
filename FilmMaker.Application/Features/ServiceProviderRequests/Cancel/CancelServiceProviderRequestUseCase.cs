using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Notifications.Common;
using FilmMaker.Application.Features.ServiceProviderRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProviderRequests.Cancel;

/// <summary>The buyer withdraws a still-pending request to a provider.</summary>
public sealed class CancelServiceProviderRequestUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CancelServiceProviderRequestUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ServiceProviderRequestStateResponse>> ExecuteAsync(
        long serviceRequestId,
        long providerRequestId,
        CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;

        var serviceRequestResult = await OwnedServiceRequest.LoadAsync(
            _context, serviceRequestId, currentUserId, cancellationToken);

        if (!serviceRequestResult.IsSuccess)
        {
            return ApplicationResult<ServiceProviderRequestStateResponse>.Failure(serviceRequestResult.Errors.ToArray());
        }

        var providerRequest = await _context.ServiceProviderRequests
            .FirstOrDefaultAsync(
                request => request.Id == providerRequestId && request.ServiceRequestId == serviceRequestId,
                cancellationToken);

        if (providerRequest is null)
        {
            return ApplicationResult<ServiceProviderRequestStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Provider request was not found."));
        }

        if (providerRequest.Status != ServiceProviderRequestStatuses.Pending)
        {
            return ApplicationResult<ServiceProviderRequestStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Only a pending request can be cancelled."));
        }

        providerRequest.Status = ServiceProviderRequestStatuses.Cancelled;
        providerRequest.RespondedAt = DateTime.UtcNow;
        providerRequest.UpdatedAt = DateTime.UtcNow;
        providerRequest.UpdatedBy = currentUserId;

        var providerUserId = await _context.ServiceProviderProfiles
            .Where(provider => provider.Id == providerRequest.ServiceProviderId)
            .Select(provider => provider.UserId)
            .FirstAsync(cancellationToken);

        NotificationWriter.Add(
            _context,
            providerUserId,
            NotificationTypes.ServiceProviderRequestCancelled,
            "Service request withdrawn",
            "The buyer withdrew a service request that was sent to you.",
            NotificationRelatedEntityTypes.ServiceProviderRequest,
            providerRequest.Id,
            currentUserId);

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ServiceProviderRequestStateResponse>.Success(
            new ServiceProviderRequestStateResponse("Provider request cancelled successfully.", providerRequest.Id, providerRequest.Status));
    }
}

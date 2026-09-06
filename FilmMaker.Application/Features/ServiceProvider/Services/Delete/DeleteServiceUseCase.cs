using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Notifications.Common;
using FilmMaker.Application.Features.ServiceProvider.Common;
using FilmMaker.Application.Features.ServiceProvider.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProvider.Services.Delete;

/// <summary>
/// Deactivate (soft delete): the service and its images stay with <c>IsActive = false</c>. Closes
/// out every request still <c>Pending</c> against it - a pending provider request is not left
/// stranded where it could still be accepted after the service is off the market.
/// </summary>
public sealed class DeleteServiceUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteServiceUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ServiceStateResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var providerResult = await CurrentServiceProviderGuard.EnsureCurrentUserIsActiveServiceProviderAsync(
            _context, _currentUserService, cancellationToken);

        if (!providerResult.IsSuccess)
        {
            return ApplicationResult<ServiceStateResponse>.Failure(providerResult.Errors.ToArray());
        }

        var serviceResult = await OwnedService.LoadAsync(
            _context, id, providerResult.Value!.Id, cancellationToken);

        if (!serviceResult.IsSuccess)
        {
            return ApplicationResult<ServiceStateResponse>.Failure(serviceResult.Errors.ToArray());
        }

        var service = serviceResult.Value!;

        if (!service.IsActive)
        {
            return ApplicationResult<ServiceStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Service is already deactivated."));
        }

        var currentUserId = _currentUserService.UserId;
        var now = DateTime.UtcNow;

        service.IsActive = false;
        service.UpdatedAt = now;
        service.UpdatedBy = currentUserId;

        var pendingRequests = await _context.ServiceProviderRequests
            .Where(request => request.ServiceId == id
                && request.IsActive
                && request.Status == ServiceProviderRequestStatuses.Pending)
            .ToListAsync(cancellationToken);

        foreach (var request in pendingRequests)
        {
            request.Status = ServiceProviderRequestStatuses.Cancelled;
            request.RespondedAt = now;
            request.UpdatedAt = now;
            request.UpdatedBy = currentUserId;

            NotificationWriter.Add(
                _context,
                request.SentByUserId,
                NotificationTypes.ServiceProviderRequestCancelled,
                "Service request closed",
                "The service is no longer available.",
                NotificationRelatedEntityTypes.ServiceProviderRequest,
                request.Id,
                currentUserId);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ServiceStateResponse>.Success(
            new ServiceStateResponse("Service deactivated successfully.", service.Id, service.IsActive));
    }
}

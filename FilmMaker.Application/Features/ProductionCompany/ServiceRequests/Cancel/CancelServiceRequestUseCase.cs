using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.ServiceRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.ServiceRequests.Cancel;

public sealed class CancelServiceRequestUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CancelServiceRequestUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ServiceRequestStateResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<ServiceRequestStateResponse>.Failure(companyResult.Errors.ToArray());
        }

        var companyId = companyResult.Value!.Id;

        var serviceRequest = await _context.ServiceRequests
            .FirstOrDefaultAsync(
                request => request.Id == id && request.ProductionCompanyId == companyId,
                cancellationToken);

        if (serviceRequest is null)
        {
            return ApplicationResult<ServiceRequestStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Service request was not found."));
        }

        if (!serviceRequest.IsActive)
        {
            return ApplicationResult<ServiceRequestStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Service request is already cancelled."));
        }

        var hasActiveBooking = await _context.ServiceBookings
            .AnyAsync(booking => booking.ServiceRequestId == id && booking.IsActive, cancellationToken);

        if (hasActiveBooking)
        {
            return ApplicationResult<ServiceRequestStateResponse>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Conflict,
                    "This service request has an active booking and cannot be cancelled."));
        }

        serviceRequest.IsActive = false;
        serviceRequest.UpdatedAt = DateTime.UtcNow;
        serviceRequest.UpdatedBy = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ServiceRequestStateResponse>.Success(
            new ServiceRequestStateResponse("Service request cancelled successfully.", serviceRequest.Id, serviceRequest.IsActive));
    }
}

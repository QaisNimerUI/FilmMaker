using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ServiceProviderRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProviderRequests.GetForServiceRequest;

/// <summary>The buyer views every provider request they sent for one of their service requests.</summary>
public sealed class GetServiceProviderRequestsForServiceRequestUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetServiceProviderRequestsForServiceRequestUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<ServiceProviderRequestSummaryResponse>>> ExecuteAsync(
        long serviceRequestId,
        string? status,
        CancellationToken cancellationToken)
    {
        if (status is not null && !ServiceProviderRequestStatuses.IsKnown(status))
        {
            return ApplicationResult<IReadOnlyList<ServiceProviderRequestSummaryResponse>>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    $"Status must be one of: {string.Join(", ", ServiceProviderRequestStatuses.All)}.",
                    "status"));
        }

        var serviceRequestResult = await OwnedServiceRequest.LoadAsync(
            _context, serviceRequestId, _currentUserService.UserId, cancellationToken);

        if (!serviceRequestResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<ServiceProviderRequestSummaryResponse>>.Failure(serviceRequestResult.Errors.ToArray());
        }

        var query = _context.ServiceProviderRequests
            .AsNoTracking()
            .Where(request => request.ServiceRequestId == serviceRequestId && request.IsActive);

        if (status is not null)
        {
            query = query.Where(request => request.Status == status);
        }

        var requests = await query
            .OrderByDescending(request => request.SentAt)
            .Select(ServiceProviderRequestProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<ServiceProviderRequestSummaryResponse>>.Success(requests);
    }
}

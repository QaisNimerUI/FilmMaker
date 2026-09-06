using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ServiceProvider.Common;
using FilmMaker.Application.Features.ServiceProviderRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProviderRequests.GetIncoming;

/// <summary>The provider's inbox: every request addressed to them, newest first, optional status filter.</summary>
public sealed class GetIncomingServiceProviderRequestsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetIncomingServiceProviderRequestsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<ServiceProviderRequestSummaryResponse>>> ExecuteAsync(
        string? status,
        CancellationToken cancellationToken)
    {
        var providerResult = await CurrentServiceProviderGuard.EnsureCurrentUserIsActiveServiceProviderAsync(
            _context, _currentUserService, cancellationToken);

        if (!providerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<ServiceProviderRequestSummaryResponse>>.Failure(providerResult.Errors.ToArray());
        }

        if (status is not null && !ServiceProviderRequestStatuses.IsKnown(status))
        {
            return ApplicationResult<IReadOnlyList<ServiceProviderRequestSummaryResponse>>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    $"Status must be one of: {string.Join(", ", ServiceProviderRequestStatuses.All)}.",
                    "status"));
        }

        var query = _context.ServiceProviderRequests
            .AsNoTracking()
            .Where(request => request.ServiceProviderId == providerResult.Value!.Id && request.IsActive);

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

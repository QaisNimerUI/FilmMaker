using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.ProductionCompany.ServiceRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.ServiceRequests.GetMine;

/// <summary>
/// Service requests the current manager personally sent, across every project they work on.
/// </summary>
public sealed class GetMyServiceRequestsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyServiceRequestsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<ServiceRequestSummaryResponse>>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<ServiceRequestSummaryResponse>>.Failure(managerResult.Errors.ToArray());
        }

        var currentUserId = _currentUserService.UserId;

        var requests = await _context.ServiceRequests
            .AsNoTracking()
            .Where(request => request.RequestedByUserId == currentUserId && request.IsActive)
            .OrderByDescending(request => request.CreatedAt)
            .Select(ServiceRequestProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<ServiceRequestSummaryResponse>>.Success(requests);
    }
}

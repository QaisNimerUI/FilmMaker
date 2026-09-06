using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.ManagementRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.ManagementRequests.GetForOwner;

/// <summary>Every active management request sent for any of the current owner's locations, newest first.</summary>
public sealed class GetLocationManagementRequestsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetLocationManagementRequestsUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<OwnerManagementRequestSummaryResponse>>> ExecuteAsync(
        string? status,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<OwnerManagementRequestSummaryResponse>>.Failure(ownerResult.Errors.ToArray());
        }

        if (status is not null && !LocationManagementStatuses.IsKnown(status))
        {
            return ApplicationResult<IReadOnlyList<OwnerManagementRequestSummaryResponse>>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    $"Status must be one of: {string.Join(", ", LocationManagementStatuses.All)}.",
                    "status"));
        }

        var ownerId = ownerResult.Value!.Id;

        var query = _context.LocationManagementAssignments
            .AsNoTracking()
            .Where(assignment => assignment.Location.LocationOwnerId == ownerId && assignment.IsActive);

        if (status is not null)
        {
            query = query.Where(assignment => assignment.Status == status);
        }

        var requests = await query
            .OrderByDescending(assignment => assignment.RequestedAt)
            .Select(OwnerManagementRequestProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<OwnerManagementRequestSummaryResponse>>.Success(requests);
    }
}

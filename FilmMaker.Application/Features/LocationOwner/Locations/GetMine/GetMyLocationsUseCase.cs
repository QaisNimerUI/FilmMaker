using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.Locations.GetMine;

public enum LocationListStatus
{
    Active,
    Archived
}

public sealed class GetMyLocationsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyLocationsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<LocationSummaryResponse>>> ExecuteAsync(
        LocationListStatus status,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<LocationSummaryResponse>>.Failure(ownerResult.Errors.ToArray());
        }

        var ownerId = ownerResult.Value!.Id;
        var wantActive = status == LocationListStatus.Active;

        var locations = await _context.Locations
            .AsNoTracking()
            .Where(location => location.LocationOwnerId == ownerId && location.IsActive == wantActive)
            .OrderByDescending(location => location.CreatedAt)
            .Select(LocationProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<LocationSummaryResponse>>.Success(locations);
    }
}

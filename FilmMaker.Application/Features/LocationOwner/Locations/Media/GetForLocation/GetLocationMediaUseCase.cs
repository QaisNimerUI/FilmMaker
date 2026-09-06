using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Media.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.Locations.Media.GetForLocation;

public sealed class GetLocationMediaUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetLocationMediaUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<LocationMediaResponse>>> ExecuteAsync(
        long locationId,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<LocationMediaResponse>>.Failure(ownerResult.Errors.ToArray());
        }

        var ownerId = ownerResult.Value!.Id;

        var locationOwned = await _context.Locations
            .AnyAsync(location => location.Id == locationId && location.LocationOwnerId == ownerId, cancellationToken);

        if (!locationOwned)
        {
            return ApplicationResult<IReadOnlyList<LocationMediaResponse>>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Location was not found."));
        }

        var media = await _context.LocationMedia
            .AsNoTracking()
            .Where(medium => medium.LocationId == locationId && medium.IsActive)
            .OrderByDescending(medium => medium.IsPrimary)
            .ThenBy(medium => medium.DisplayOrder)
            .Select(medium => new LocationMediaResponse(
                medium.Id,
                medium.LocationId,
                medium.FileUrl,
                medium.MediaType,
                medium.DisplayOrder,
                medium.IsPrimary,
                medium.IsActive,
                medium.CreatedAt,
                medium.UpdatedAt))
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<LocationMediaResponse>>.Success(media);
    }
}

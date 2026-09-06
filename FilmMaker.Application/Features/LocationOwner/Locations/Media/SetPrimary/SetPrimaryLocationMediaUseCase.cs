using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Media.Common;

namespace FilmMaker.Application.Features.LocationOwner.Locations.Media.SetPrimary;

public sealed class SetPrimaryLocationMediaUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public SetPrimaryLocationMediaUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<LocationMediaResponse>> ExecuteAsync(
        long locationId,
        long mediaId,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<LocationMediaResponse>.Failure(ownerResult.Errors.ToArray());
        }

        var locationResult = await OwnedLocation.LoadAsync(
            _context, locationId, ownerResult.Value!.Id, cancellationToken, includeMedia: true);

        if (!locationResult.IsSuccess)
        {
            return ApplicationResult<LocationMediaResponse>.Failure(locationResult.Errors.ToArray());
        }

        var location = locationResult.Value!;
        var medium = location.LocationMedia.FirstOrDefault(medium => medium.Id == mediaId && medium.IsActive);

        if (medium is null)
        {
            return ApplicationResult<LocationMediaResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Location media was not found."));
        }

        var currentUserId = _currentUserService.UserId;
        var now = DateTime.UtcNow;

        foreach (var sibling in location.LocationMedia.Where(sibling => sibling.IsActive && sibling.IsPrimary && sibling.Id != mediaId))
        {
            sibling.IsPrimary = false;
            sibling.UpdatedAt = now;
            sibling.UpdatedBy = currentUserId;
        }

        if (!medium.IsPrimary)
        {
            medium.IsPrimary = true;
            medium.UpdatedAt = now;
            medium.UpdatedBy = currentUserId;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<LocationMediaResponse>.Success(LocationMediaMapping.ToResponse(medium));
    }
}

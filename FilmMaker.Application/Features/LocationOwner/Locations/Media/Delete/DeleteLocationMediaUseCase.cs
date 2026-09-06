using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Common;

namespace FilmMaker.Application.Features.LocationOwner.Locations.Media.Delete;

public sealed class DeleteLocationMediaUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteLocationMediaUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<LocationStateResponse>> ExecuteAsync(
        long locationId,
        long mediaId,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<LocationStateResponse>.Failure(ownerResult.Errors.ToArray());
        }

        var locationResult = await OwnedLocation.LoadAsync(
            _context, locationId, ownerResult.Value!.Id, cancellationToken, includeMedia: true);

        if (!locationResult.IsSuccess)
        {
            return ApplicationResult<LocationStateResponse>.Failure(locationResult.Errors.ToArray());
        }

        var location = locationResult.Value!;
        var medium = location.LocationMedia.FirstOrDefault(medium => medium.Id == mediaId && medium.IsActive);

        if (medium is null)
        {
            return ApplicationResult<LocationStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Location media was not found or is already deleted."));
        }

        var isLastImage = medium.MediaType == LocationMediaTypes.Image
            && location.LocationMedia.Count(other => other.IsActive && other.MediaType == LocationMediaTypes.Image) == 1;

        if (isLastImage)
        {
            return ApplicationResult<LocationStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "A location must keep at least one image."));
        }

        var currentUserId = _currentUserService.UserId;
        var now = DateTime.UtcNow;

        medium.IsActive = false;
        medium.IsPrimary = false;
        medium.UpdatedAt = now;
        medium.UpdatedBy = currentUserId;

        // Promote the next remaining media item to primary so the location always has one.
        var nextPrimary = location.LocationMedia
            .Where(other => other.IsActive && other.Id != mediaId)
            .OrderByDescending(other => other.MediaType == LocationMediaTypes.Image)
            .ThenBy(other => other.DisplayOrder)
            .FirstOrDefault();

        if (nextPrimary is not null && !location.LocationMedia.Any(other => other.IsActive && other.Id != mediaId && other.IsPrimary))
        {
            nextPrimary.IsPrimary = true;
            nextPrimary.UpdatedAt = now;
            nextPrimary.UpdatedBy = currentUserId;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<LocationStateResponse>.Success(
            new LocationStateResponse("Location media deleted successfully.", medium.Id, medium.IsActive));
    }
}

using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Media.Common;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.LocationOwner.Locations.Media.Add;

public sealed record AddLocationMediaRequest(
    AssetFile File,
    bool? IsPrimary,
    int? DisplayOrder);

public sealed class AddLocationMediaUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAssetFileStorage _assetFileStorage;

    public AddLocationMediaUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService,
        IAssetFileStorage assetFileStorage)
    {
        _context = context;
        _currentUserService = currentUserService;
        _assetFileStorage = assetFileStorage;
    }

    public async Task<ApplicationResult<LocationMediaResponse>> ExecuteAsync(
        long locationId,
        AddLocationMediaRequest request,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<LocationMediaResponse>.Failure(ownerResult.Errors.ToArray());
        }

        var fileResult = LocationMediaValidation.Validate(request.File);
        if (!fileResult.IsSuccess)
        {
            return ApplicationResult<LocationMediaResponse>.Failure(fileResult.Errors.ToArray());
        }

        var locationResult = await OwnedLocation.LoadAsync(
            _context, locationId, ownerResult.Value!.Id, cancellationToken, includeMedia: true);

        if (!locationResult.IsSuccess)
        {
            return ApplicationResult<LocationMediaResponse>.Failure(locationResult.Errors.ToArray());
        }

        var location = locationResult.Value!;

        if (!location.IsActive)
        {
            return ApplicationResult<LocationMediaResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "An archived location cannot receive media. Restore it first."));
        }

        var activeMedia = location.LocationMedia.Where(medium => medium.IsActive).ToList();

        if (activeMedia.Count >= LocationMediaValidation.MaxMediaPerLocation)
        {
            return ApplicationResult<LocationMediaResponse>.Failure(new ApplicationError(
                ApplicationErrorType.Conflict,
                $"A location cannot have more than {LocationMediaValidation.MaxMediaPerLocation} media items."));
        }

        var currentUserId = _currentUserService.UserId;
        var fileUrl = await _assetFileStorage.SaveLocationMediaAsync(request.File, cancellationToken);

        var makePrimary = request.IsPrimary == true || activeMedia.Count == 0;

        if (makePrimary)
        {
            foreach (var medium in activeMedia.Where(medium => medium.IsPrimary))
            {
                medium.IsPrimary = false;
                medium.UpdatedAt = DateTime.UtcNow;
                medium.UpdatedBy = currentUserId;
            }
        }

        var displayOrder = request.DisplayOrder
            ?? (activeMedia.Count == 0 ? 0 : activeMedia.Max(medium => medium.DisplayOrder) + 1);

        var newMedium = new LocationMedium
        {
            LocationId = location.Id,
            FileUrl = fileUrl,
            MediaType = fileResult.Value!,
            DisplayOrder = displayOrder,
            IsPrimary = makePrimary,
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.LocationMedia.Add(newMedium);
        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<LocationMediaResponse>.Success(LocationMediaMapping.ToResponse(newMedium));
    }
}

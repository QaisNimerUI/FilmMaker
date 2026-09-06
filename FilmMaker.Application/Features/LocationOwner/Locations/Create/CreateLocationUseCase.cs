using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Media.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.Locations.Create;

public sealed record CreateLocationRequest(
    long LocationTypeId,
    long CityId,
    string Name,
    string? Description,
    string? Address,
    decimal? Latitude,
    decimal? Longitude,
    decimal? DailyPrice,
    decimal? HourlyPrice,
    bool IsThisLocationPublic,
    IReadOnlyList<AssetFile> Images);

public sealed class CreateLocationUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAssetFileStorage _assetFileStorage;

    public CreateLocationUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService,
        IAssetFileStorage assetFileStorage)
    {
        _context = context;
        _currentUserService = currentUserService;
        _assetFileStorage = assetFileStorage;
    }

    public async Task<ApplicationResult<LocationResponse>> ExecuteAsync(
        CreateLocationRequest request,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<LocationResponse>.Failure(ownerResult.Errors.ToArray());
        }

        var ownerId = ownerResult.Value!.Id;
        var currentUserId = _currentUserService.UserId;

        var validationResult = Validate(request);
        if (!validationResult.IsSuccess)
        {
            return ApplicationResult<LocationResponse>.Failure(validationResult.Errors.ToArray());
        }

        var locationTypeActive = await _context.LocationTypes
            .AnyAsync(locationType => locationType.Id == request.LocationTypeId && locationType.IsActive, cancellationToken);

        if (!locationTypeActive)
        {
            return ApplicationResult<LocationResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Location type was not found or is inactive.", "locationTypeId"));
        }

        var cityActive = await _context.Cities
            .AnyAsync(city => city.Id == request.CityId && city.IsActive, cancellationToken);

        if (!cityActive)
        {
            return ApplicationResult<LocationResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "City was not found or is inactive.", "cityId"));
        }

        // Files are written before the row is saved; an orphaned file on a later SaveChanges failure
        // is accepted here and cleaned up by the storage-hardening pass (see known issues).
        var savedPaths = new List<string>(request.Images.Count);
        foreach (var image in request.Images)
        {
            savedPaths.Add(await _assetFileStorage.SaveLocationMediaAsync(image, cancellationToken));
        }

        var location = new Location
        {
            LocationOwnerId = ownerId,
            LocationTypeId = request.LocationTypeId,
            CityId = request.CityId,
            Name = request.Name.Trim(),
            Description = LocationValidation.NormalizeOptionalText(request.Description),
            Address = LocationValidation.NormalizeOptionalText(request.Address),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            DailyPrice = request.DailyPrice,
            HourlyPrice = request.HourlyPrice,
            IsThisLocationPublic = request.IsThisLocationPublic,
            IsActive = true,
            CreatedBy = currentUserId
        };

        for (var index = 0; index < savedPaths.Count; index++)
        {
            location.LocationMedia.Add(new LocationMedium
            {
                FileUrl = savedPaths[index],
                MediaType = LocationMediaTypes.Image,
                DisplayOrder = index,
                IsPrimary = index == 0,
                IsActive = true,
                CreatedBy = currentUserId
            });
        }

        _context.Locations.Add(location);
        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.Locations
            .AsNoTracking()
            .Where(saved => saved.Id == location.Id)
            .Select(LocationProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<LocationResponse>.Success(response);
    }

    private static ApplicationResult<bool> Validate(CreateLocationRequest request)
    {
        var fieldError = LocationValidation.Name(request.Name)
            ?? LocationValidation.Address(request.Address)
            ?? LocationValidation.Latitude(request.Latitude)
            ?? LocationValidation.Longitude(request.Longitude)
            ?? LocationValidation.Price(request.DailyPrice, "dailyPrice")
            ?? LocationValidation.Price(request.HourlyPrice, "hourlyPrice");

        if (fieldError is not null)
        {
            return ApplicationResult<bool>.Failure(fieldError);
        }

        if (request.Images.Count == 0)
        {
            return ApplicationResult<bool>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "At least one image is required.", "images"));
        }

        if (request.Images.Count > LocationMediaValidation.MaxMediaPerLocation)
        {
            return ApplicationResult<bool>.Failure(new ApplicationError(
                ApplicationErrorType.Validation,
                $"A location cannot have more than {LocationMediaValidation.MaxMediaPerLocation} images.",
                "images"));
        }

        foreach (var image in request.Images)
        {
            var mediaResult = LocationMediaValidation.Validate(image);
            if (!mediaResult.IsSuccess)
            {
                return ApplicationResult<bool>.Failure(mediaResult.Errors.ToArray());
            }

            if (mediaResult.Value != LocationMediaTypes.Image)
            {
                return ApplicationResult<bool>.Failure(new ApplicationError(
                    ApplicationErrorType.Validation, "Only images can be uploaded when creating a location.", "images"));
            }
        }

        return ApplicationResult<bool>.Success(true);
    }
}

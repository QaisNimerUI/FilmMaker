using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Profiles.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Profiles.ServiceProviders.Update;

public sealed record UpdateServiceProviderProfileRequest(
    string FullName,
    string? Iban,
    long ServiceTypeId,
    string? Description,
    decimal? StartingPrice,
    AssetFile? ProfileImageFile,
    IReadOnlyList<long> CityIds);

public sealed class UpdateServiceProviderProfileUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAssetFileStorage _assetFileStorage;

    public UpdateServiceProviderProfileUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService,
        IAssetFileStorage assetFileStorage)
    {
        _context = context;
        _currentUserService = currentUserService;
        _assetFileStorage = assetFileStorage;
    }

    public async Task<ApplicationResult<ProfileUpdatedResponse>> ExecuteAsync(
        UpdateServiceProviderProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userResult = await CurrentUserProfileGuard.GetCurrentUserForRoleAsync(
            _context,
            _currentUserService,
            UserRoles.ServiceProvider,
            cancellationToken);

        if (!userResult.IsSuccess)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(userResult.Errors.ToArray());
        }

        var validationError = Validate(request);
        if (validationError is not null)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(validationError);
        }

        var serviceTypeExists = await _context.ServiceTypes
            .AnyAsync(serviceType => serviceType.Id == request.ServiceTypeId && serviceType.IsActive, cancellationToken);

        if (!serviceTypeExists)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Service type does not exist or is inactive.", nameof(request.ServiceTypeId)));
        }

        var cityIds = request.CityIds.Distinct().ToArray();
        var activeCityCount = await _context.Cities
            .CountAsync(city => cityIds.Contains(city.Id) && city.IsActive, cancellationToken);

        if (activeCityCount != cityIds.Length)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    "One or more selected cities do not exist or are inactive.",
                    nameof(request.CityIds)));
        }

        var user = userResult.Value!;
        var profile = await _context.ServiceProviderProfiles
            .Include(profile => profile.ServiceProviderCities)
            .FirstOrDefaultAsync(profile => profile.UserId == user.Id && profile.IsActive, cancellationToken);

        if (profile is null)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Service Provider profile was not found for the current user."));
        }

        profile.FullName = request.FullName.Trim();
        profile.Iban = ProfileValidation.NormalizeOptionalText(request.Iban);
        profile.ServiceTypeId = request.ServiceTypeId;
        profile.Description = ProfileValidation.NormalizeOptionalText(request.Description);
        profile.StartingPrice = request.StartingPrice;
        if (request.ProfileImageFile is not null)
        {
            profile.ProfileImage = await _assetFileStorage.SaveServiceProviderProfileImageAsync(
                request.ProfileImageFile,
                cancellationToken);
        }
        profile.UpdatedBy = user.Id;
        profile.UpdatedAt = DateTime.UtcNow;

        SyncCities(profile, cityIds, user.Id);

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ProfileUpdatedResponse>.Success(
            new ProfileUpdatedResponse("Profile updated successfully.", profile.Id, user.Id, user.Role));
    }

    private static ApplicationError? Validate(UpdateServiceProviderProfileRequest request)
    {
        return ProfileValidation.RequiredText(request.FullName, nameof(request.FullName), 200)
            ?? ProfileValidation.OptionalText(request.Iban, nameof(request.Iban), 100)
            ?? ValidateProfileImageFile(request.ProfileImageFile)
            ?? ProfileValidation.RequiredId(request.ServiceTypeId, nameof(request.ServiceTypeId))
            ?? ProfileValidation.NonNegative(request.StartingPrice, nameof(request.StartingPrice))
            ?? ProfileValidation.CityIds(request.CityIds, nameof(request.CityIds))
            ?? ValidateDuplicateIds(request.CityIds);
    }

    private static ApplicationError? ValidateProfileImageFile(AssetFile? profileImageFile)
    {
        if (profileImageFile is null)
        {
            return null;
        }

        const long maxProfileImageSizeInBytes = 2 * 1024 * 1024;
        string[] allowedContentTypes = ["image/jpeg", "image/png", "image/webp"];

        if (profileImageFile.Length <= 0)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "Profile image file cannot be empty.",
                nameof(UpdateServiceProviderProfileRequest.ProfileImageFile));
        }

        if (profileImageFile.Length > maxProfileImageSizeInBytes)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "Profile image file size cannot exceed 2 MB.",
                nameof(UpdateServiceProviderProfileRequest.ProfileImageFile));
        }

        if (!allowedContentTypes.Contains(profileImageFile.ContentType, StringComparer.OrdinalIgnoreCase))
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "Profile image file must be a JPG, PNG, or WebP image.",
                nameof(UpdateServiceProviderProfileRequest.ProfileImageFile));
        }

        return null;
    }

    private static ApplicationError? ValidateDuplicateIds(IReadOnlyList<long> cityIds)
    {
        if (cityIds.Count != cityIds.Distinct().Count())
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "City ids cannot contain duplicates.",
                nameof(UpdateServiceProviderProfileRequest.CityIds));
        }

        return null;
    }

    private static void SyncCities(ServiceProviderProfile profile, IEnumerable<long> selectedCityIds, long userId)
    {
        var selectedCityIdSet = selectedCityIds.ToHashSet();

        foreach (var existingCity in profile.ServiceProviderCities)
        {
            var shouldBeActive = selectedCityIdSet.Contains(existingCity.CityId);
            if (existingCity.IsActive != shouldBeActive)
            {
                existingCity.IsActive = shouldBeActive;
                existingCity.UpdatedBy = userId;
                existingCity.UpdatedAt = DateTime.UtcNow;
            }
        }

        var existingCityIds = profile.ServiceProviderCities
            .Select(city => city.CityId)
            .ToHashSet();

        foreach (var cityId in selectedCityIdSet.Where(cityId => !existingCityIds.Contains(cityId)))
        {
            profile.ServiceProviderCities.Add(new ServiceProviderCity
            {
                CityId = cityId,
                IsActive = true,
                CreatedBy = userId
            });
        }
    }
}

using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Profiles.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Profiles.ServiceProviders.Create;

public sealed record CreateServiceProviderProfileRequest(
    string FullName,
    string? Iban,
    long ServiceTypeId,
    string? Description,
    decimal? StartingPrice,
    AssetFile? ProfileImageFile,
    IReadOnlyList<long> CityIds);

public sealed class CreateServiceProviderProfileUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAssetFileStorage _assetFileStorage;

    public CreateServiceProviderProfileUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService,
        IAssetFileStorage assetFileStorage)
    {
        _context = context;
        _currentUserService = currentUserService;
        _assetFileStorage = assetFileStorage;
    }

    public async Task<ApplicationResult<ProfileCreatedResponse>> ExecuteAsync(
        CreateServiceProviderProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userResult = await CurrentUserProfileGuard.GetCurrentUserForRoleAsync(
            _context,
            _currentUserService,
            UserRoles.ServiceProvider,
            cancellationToken);

        if (!userResult.IsSuccess)
        {
            return ApplicationResult<ProfileCreatedResponse>.Failure(userResult.Errors.ToArray());
        }

        var validationError = Validate(request);
        if (validationError is not null)
        {
            return ApplicationResult<ProfileCreatedResponse>.Failure(validationError);
        }

        var user = userResult.Value!;
        if (await _context.ServiceProviderProfiles.AnyAsync(profile => profile.UserId == user.Id, cancellationToken))
        {
            return ApplicationResult<ProfileCreatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Service Provider profile already exists for the current user."));
        }

        var serviceTypeExists = await _context.ServiceTypes
            .AnyAsync(serviceType => serviceType.Id == request.ServiceTypeId && serviceType.IsActive, cancellationToken);

        if (!serviceTypeExists)
        {
            return ApplicationResult<ProfileCreatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Service type does not exist or is inactive.", nameof(request.ServiceTypeId)));
        }

        var cityIds = request.CityIds.Distinct().ToArray();
        var activeCityCount = await _context.Cities
            .CountAsync(city => cityIds.Contains(city.Id) && city.IsActive, cancellationToken);

        if (activeCityCount != cityIds.Length)
        {
            return ApplicationResult<ProfileCreatedResponse>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    "One or more selected cities do not exist or are inactive.",
                nameof(request.CityIds)));
        }

        var profileImagePath = request.ProfileImageFile is null
            ? null
            : await _assetFileStorage.SaveServiceProviderProfileImageAsync(request.ProfileImageFile, cancellationToken);

        var profile = new ServiceProviderProfile
        {
            UserId = user.Id,
            FullName = request.FullName.Trim(),
            Iban = ProfileValidation.NormalizeOptionalText(request.Iban),
            ServiceTypeId = request.ServiceTypeId,
            Description = ProfileValidation.NormalizeOptionalText(request.Description),
            StartingPrice = request.StartingPrice,
            ProfileImage = profileImagePath,
            IsActive = true,
            CreatedBy = user.Id
        };

        foreach (var cityId in cityIds)
        {
            profile.ServiceProviderCities.Add(new ServiceProviderCity
            {
                CityId = cityId,
                IsActive = true,
                CreatedBy = user.Id
            });
        }

        _context.ServiceProviderProfiles.Add(profile);
        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ProfileCreatedResponse>.Success(
            new ProfileCreatedResponse("Profile created successfully.", profile.Id, user.Id, user.Role));
    }

    private static ApplicationError? Validate(CreateServiceProviderProfileRequest request)
    {
        return ProfileValidation.RequiredText(request.FullName, nameof(request.FullName), 200)
            ?? ProfileValidation.OptionalText(request.Iban, nameof(request.Iban), 100)
            ?? ValidateProfileImageFile(request.ProfileImageFile)
            ?? ProfileValidation.RequiredId(request.ServiceTypeId, nameof(request.ServiceTypeId))
            ?? ProfileValidation.NonNegative(request.StartingPrice, nameof(request.StartingPrice))
            ?? ProfileValidation.CityIds(request.CityIds, nameof(request.CityIds));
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
                nameof(CreateServiceProviderProfileRequest.ProfileImageFile));
        }

        if (profileImageFile.Length > maxProfileImageSizeInBytes)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "Profile image file size cannot exceed 2 MB.",
                nameof(CreateServiceProviderProfileRequest.ProfileImageFile));
        }

        if (!allowedContentTypes.Contains(profileImageFile.ContentType, StringComparer.OrdinalIgnoreCase))
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "Profile image file must be a JPG, PNG, or WebP image.",
                nameof(CreateServiceProviderProfileRequest.ProfileImageFile));
        }

        return null;
    }
}

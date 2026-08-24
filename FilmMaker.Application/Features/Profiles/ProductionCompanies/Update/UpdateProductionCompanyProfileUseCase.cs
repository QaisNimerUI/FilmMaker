using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Profiles.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Profiles.ProductionCompanies.Update;

public sealed record UpdateProductionCompanyProfileRequest(
    string ProductionCompanyName,
    long CountryId,
    long CityId,
    IReadOnlyList<long> ProductionTypeIds,
    string? ProductionCompanyDescription,
    string? Website,
    AssetFile? LogoFile);

public sealed class UpdateProductionCompanyProfileUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAssetFileStorage _assetFileStorage;

    public UpdateProductionCompanyProfileUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService,
        IAssetFileStorage assetFileStorage)
    {
        _context = context;
        _currentUserService = currentUserService;
        _assetFileStorage = assetFileStorage;
    }

    public async Task<ApplicationResult<ProfileUpdatedResponse>> ExecuteAsync(
        UpdateProductionCompanyProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userResult = await CurrentUserProfileGuard.GetCurrentUserForRoleAsync(
            _context,
            _currentUserService,
            UserRoles.ProductionCompany,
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

        var countryExists = await _context.Countries
            .AnyAsync(country => country.Id == request.CountryId && country.IsActive, cancellationToken);

        if (!countryExists)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Country does not exist or is inactive.", nameof(request.CountryId)));
        }

        var cityExists = await _context.Cities
            .AnyAsync(
                city => city.Id == request.CityId
                    && city.CountryId == request.CountryId
                    && city.IsActive,
                cancellationToken);

        if (!cityExists)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    "City does not exist, is inactive, or does not belong to the selected country.",
                    nameof(request.CityId)));
        }

        var productionTypeIds = request.ProductionTypeIds.Distinct().ToArray();
        var activeProductionTypeCount = await _context.ProjectTypes
            .CountAsync(
                projectType => productionTypeIds.Contains(projectType.Id) && projectType.IsActive,
                cancellationToken);

        if (activeProductionTypeCount != productionTypeIds.Length)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    "One or more selected production types do not exist or are inactive.",
                    nameof(request.ProductionTypeIds)));
        }

        var user = userResult.Value!;
        var profile = await _context.ProductionCompanyProfiles
            .Include(profile => profile.ProductionCompanyProductionTypes)
            .FirstOrDefaultAsync(profile => profile.UserId == user.Id && profile.IsActive, cancellationToken);

        if (profile is null)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Production Company profile was not found for the current user."));
        }

        if (request.LogoFile is not null)
        {
            profile.Logo = await _assetFileStorage.SaveProductionCompanyLogoAsync(request.LogoFile, cancellationToken);
        }

        profile.ProductionCompanyName = request.ProductionCompanyName.Trim();
        profile.CountryId = request.CountryId;
        profile.CityId = request.CityId;
        profile.ProductionCompanyDescription = ProfileValidation.NormalizeOptionalText(request.ProductionCompanyDescription);
        profile.Website = ProfileValidation.NormalizeOptionalText(request.Website);
        profile.UpdatedBy = user.Id;
        profile.UpdatedAt = DateTime.UtcNow;

        SyncProductionTypes(profile, productionTypeIds, user.Id);

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ProfileUpdatedResponse>.Success(
            new ProfileUpdatedResponse("Profile updated successfully.", profile.Id, user.Id, user.Role));
    }

    private static ApplicationError? Validate(UpdateProductionCompanyProfileRequest request)
    {
        return ProfileValidation.RequiredText(request.ProductionCompanyName, nameof(request.ProductionCompanyName), 200)
            ?? ProfileValidation.OptionalText(request.Website, nameof(request.Website), 500)
            ?? ValidateLogoFile(request.LogoFile)
            ?? ProfileValidation.RequiredId(request.CountryId, nameof(request.CountryId))
            ?? ProfileValidation.RequiredId(request.CityId, nameof(request.CityId))
            ?? ValidateProductionTypeIds(request.ProductionTypeIds);
    }

    private static ApplicationError? ValidateLogoFile(AssetFile? logoFile)
    {
        if (logoFile is null)
        {
            return null;
        }

        const long maxLogoSizeInBytes = 2 * 1024 * 1024;
        string[] allowedContentTypes = ["image/jpeg", "image/png", "image/webp"];

        if (logoFile.Length <= 0)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "Logo file cannot be empty.",
                nameof(UpdateProductionCompanyProfileRequest.LogoFile));
        }

        if (logoFile.Length > maxLogoSizeInBytes)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "Logo file size cannot exceed 2 MB.",
                nameof(UpdateProductionCompanyProfileRequest.LogoFile));
        }

        if (!allowedContentTypes.Contains(logoFile.ContentType, StringComparer.OrdinalIgnoreCase))
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "Logo file must be a JPG, PNG, or WebP image.",
                nameof(UpdateProductionCompanyProfileRequest.LogoFile));
        }

        return null;
    }

    private static ApplicationError? ValidateProductionTypeIds(IReadOnlyList<long>? productionTypeIds)
    {
        if (productionTypeIds is null || productionTypeIds.Count == 0)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "At least one production type is required.",
                nameof(UpdateProductionCompanyProfileRequest.ProductionTypeIds));
        }

        if (productionTypeIds.Any(productionTypeId => productionTypeId <= 0))
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "Production type ids must be positive.",
                nameof(UpdateProductionCompanyProfileRequest.ProductionTypeIds));
        }

        if (productionTypeIds.Count != productionTypeIds.Distinct().Count())
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "Production type ids cannot contain duplicates.",
                nameof(UpdateProductionCompanyProfileRequest.ProductionTypeIds));
        }

        return null;
    }

    private static void SyncProductionTypes(
        ProductionCompanyProfile profile,
        IEnumerable<long> selectedProductionTypeIds,
        long userId)
    {
        var selectedProductionTypeIdSet = selectedProductionTypeIds.ToHashSet();

        foreach (var existingType in profile.ProductionCompanyProductionTypes)
        {
            var shouldBeActive = selectedProductionTypeIdSet.Contains(existingType.ProjectTypeId);
            if (existingType.IsActive != shouldBeActive)
            {
                existingType.IsActive = shouldBeActive;
                existingType.UpdatedBy = userId;
                existingType.UpdatedAt = DateTime.UtcNow;
            }
        }

        var existingTypeIds = profile.ProductionCompanyProductionTypes
            .Select(type => type.ProjectTypeId)
            .ToHashSet();

        foreach (var productionTypeId in selectedProductionTypeIdSet.Where(typeId => !existingTypeIds.Contains(typeId)))
        {
            profile.ProductionCompanyProductionTypes.Add(new ProductionCompanyProductionType
            {
                ProjectTypeId = productionTypeId,
                IsActive = true,
                CreatedBy = userId
            });
        }
    }
}

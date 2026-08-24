using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Profiles.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Profiles.ProductionCompanies.Create;

public sealed record CreateProductionCompanyProfileRequest(
    string ProductionCompanyName,
    long CountryId,
    long CityId,
    IReadOnlyList<long> ProductionTypeIds,
    string? ProductionCompanyDescription,
    string? Website,
    AssetFile? LogoFile);

public sealed class CreateProductionCompanyProfileUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAssetFileStorage _assetFileStorage;

    public CreateProductionCompanyProfileUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService,
        IAssetFileStorage assetFileStorage)
    {
        _context = context;
        _currentUserService = currentUserService;
        _assetFileStorage = assetFileStorage;
    }

    public async Task<ApplicationResult<ProfileCreatedResponse>> ExecuteAsync(
        CreateProductionCompanyProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userResult = await CurrentUserProfileGuard.GetCurrentUserForRoleAsync(
            _context,
            _currentUserService,
            UserRoles.ProductionCompany,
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
        if (await _context.ProductionCompanyProfiles.AnyAsync(profile => profile.UserId == user.Id, cancellationToken))
        {
            return ApplicationResult<ProfileCreatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Production Company profile already exists for the current user."));
        }

        var countryExists = await _context.Countries
            .AnyAsync(country => country.Id == request.CountryId && country.IsActive, cancellationToken);

        if (!countryExists)
        {
            return ApplicationResult<ProfileCreatedResponse>.Failure(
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
            return ApplicationResult<ProfileCreatedResponse>.Failure(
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
            return ApplicationResult<ProfileCreatedResponse>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    "One or more selected production types do not exist or are inactive.",
            nameof(request.ProductionTypeIds)));
        }

        var logoPath = request.LogoFile is null
            ? null
            : await _assetFileStorage.SaveProductionCompanyLogoAsync(request.LogoFile, cancellationToken);

        var profile = new ProductionCompanyProfile
        {
            UserId = user.Id,
            ProductionCompanyName = request.ProductionCompanyName.Trim(),
            CountryId = request.CountryId,
            CityId = request.CityId,
            ProductionCompanyDescription = ProfileValidation.NormalizeOptionalText(request.ProductionCompanyDescription),
            Website = ProfileValidation.NormalizeOptionalText(request.Website),
            Logo = logoPath,
            IsActive = true,
            CreatedBy = user.Id
        };

        foreach (var productionTypeId in productionTypeIds)
        {
            profile.ProductionCompanyProductionTypes.Add(new ProductionCompanyProductionType
            {
                ProjectTypeId = productionTypeId,
                IsActive = true,
                CreatedBy = user.Id
            });
        }

        _context.ProductionCompanyProfiles.Add(profile);
        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ProfileCreatedResponse>.Success(
            new ProfileCreatedResponse("Profile created successfully.", profile.Id, user.Id, user.Role));
    }

    private static ApplicationError? Validate(CreateProductionCompanyProfileRequest request)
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
                nameof(CreateProductionCompanyProfileRequest.LogoFile));
        }

        if (logoFile.Length > maxLogoSizeInBytes)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "Logo file size cannot exceed 2 MB.",
                nameof(CreateProductionCompanyProfileRequest.LogoFile));
        }

        if (!allowedContentTypes.Contains(logoFile.ContentType, StringComparer.OrdinalIgnoreCase))
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "Logo file must be a JPG, PNG, or WebP image.",
                nameof(CreateProductionCompanyProfileRequest.LogoFile));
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
                nameof(CreateProductionCompanyProfileRequest.ProductionTypeIds));
        }

        if (productionTypeIds.Any(productionTypeId => productionTypeId <= 0))
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "Production type ids must be positive.",
                nameof(CreateProductionCompanyProfileRequest.ProductionTypeIds));
        }

        if (productionTypeIds.Count != productionTypeIds.Distinct().Count())
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "Production type ids cannot contain duplicates.",
                nameof(CreateProductionCompanyProfileRequest.ProductionTypeIds));
        }

        return null;
    }
}

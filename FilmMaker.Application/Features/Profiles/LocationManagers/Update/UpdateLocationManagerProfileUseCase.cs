using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Profiles.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Profiles.LocationManagers.Update;

public sealed record UpdateLocationManagerProfileRequest(
    string FullName,
    string? Iban,
    int? YearsOfExperience,
    decimal? CommissionPercentage,
    string? Bio,
    IReadOnlyList<long> CityIds);

public sealed class UpdateLocationManagerProfileUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateLocationManagerProfileUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ProfileUpdatedResponse>> ExecuteAsync(
        UpdateLocationManagerProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userResult = await CurrentUserProfileGuard.GetCurrentUserForRoleAsync(
            _context,
            _currentUserService,
            UserRoles.LocationManager,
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
        var profile = await _context.LocationManagerProfiles
            .Include(profile => profile.LocationManagerCities)
            .FirstOrDefaultAsync(profile => profile.UserId == user.Id && profile.IsActive, cancellationToken);

        if (profile is null)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Location Manager profile was not found for the current user."));
        }

        profile.FullName = request.FullName.Trim();
        profile.Iban = ProfileValidation.NormalizeOptionalText(request.Iban);
        profile.YearsOfExperience = request.YearsOfExperience;
        profile.CommissionPercentage = request.CommissionPercentage;
        profile.Bio = ProfileValidation.NormalizeOptionalText(request.Bio);
        profile.UpdatedBy = user.Id;
        profile.UpdatedAt = DateTime.UtcNow;

        SyncCities(profile, cityIds, user.Id);

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ProfileUpdatedResponse>.Success(
            new ProfileUpdatedResponse("Profile updated successfully.", profile.Id, user.Id, user.Role));
    }

    private static ApplicationError? Validate(UpdateLocationManagerProfileRequest request)
    {
        return ProfileValidation.RequiredText(request.FullName, nameof(request.FullName), 200)
            ?? ProfileValidation.OptionalText(request.Iban, nameof(request.Iban), 100)
            ?? ProfileValidation.OptionalText(request.Bio, nameof(request.Bio), null)
            ?? ProfileValidation.NonNegative(request.YearsOfExperience, nameof(request.YearsOfExperience))
            ?? ProfileValidation.Percentage(request.CommissionPercentage, nameof(request.CommissionPercentage))
            ?? ProfileValidation.CityIds(request.CityIds, nameof(request.CityIds))
            ?? ValidateDuplicateIds(request.CityIds);
    }

    private static ApplicationError? ValidateDuplicateIds(IReadOnlyList<long> cityIds)
    {
        if (cityIds.Count != cityIds.Distinct().Count())
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "City ids cannot contain duplicates.",
                nameof(UpdateLocationManagerProfileRequest.CityIds));
        }

        return null;
    }

    private static void SyncCities(LocationManagerProfile profile, IEnumerable<long> selectedCityIds, long userId)
    {
        var selectedCityIdSet = selectedCityIds.ToHashSet();

        foreach (var existingCity in profile.LocationManagerCities)
        {
            var shouldBeActive = selectedCityIdSet.Contains(existingCity.CityId);
            if (existingCity.IsActive != shouldBeActive)
            {
                existingCity.IsActive = shouldBeActive;
                existingCity.UpdatedBy = userId;
                existingCity.UpdatedAt = DateTime.UtcNow;
            }
        }

        var existingCityIds = profile.LocationManagerCities
            .Select(city => city.CityId)
            .ToHashSet();

        foreach (var cityId in selectedCityIdSet.Where(cityId => !existingCityIds.Contains(cityId)))
        {
            profile.LocationManagerCities.Add(new LocationManagerCity
            {
                CityId = cityId,
                IsActive = true,
                CreatedBy = userId
            });
        }
    }
}

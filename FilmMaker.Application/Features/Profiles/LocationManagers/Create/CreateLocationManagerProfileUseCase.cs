using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Profiles.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Profiles.LocationManagers.Create;

public sealed record CreateLocationManagerProfileRequest(
    string FullName,
    string? Iban,
    int? YearsOfExperience,
    decimal? CommissionPercentage,
    string? Bio,
    IReadOnlyList<long> CityIds);

public sealed class CreateLocationManagerProfileUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateLocationManagerProfileUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ProfileCreatedResponse>> ExecuteAsync(
        CreateLocationManagerProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userResult = await CurrentUserProfileGuard.GetCurrentUserForRoleAsync(
            _context,
            _currentUserService,
            UserRoles.LocationManager,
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
        if (await _context.LocationManagerProfiles.AnyAsync(profile => profile.UserId == user.Id, cancellationToken))
        {
            return ApplicationResult<ProfileCreatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Location Manager profile already exists for the current user."));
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

        var profile = new LocationManagerProfile
        {
            UserId = user.Id,
            FullName = request.FullName.Trim(),
            Iban = ProfileValidation.NormalizeOptionalText(request.Iban),
            YearsOfExperience = request.YearsOfExperience,
            CommissionPercentage = request.CommissionPercentage,
            Bio = ProfileValidation.NormalizeOptionalText(request.Bio),
            IsActive = true,
            CreatedBy = user.Id
        };

        foreach (var cityId in cityIds)
        {
            profile.LocationManagerCities.Add(new LocationManagerCity
            {
                CityId = cityId,
                IsActive = true,
                CreatedBy = user.Id
            });
        }

        _context.LocationManagerProfiles.Add(profile);
        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ProfileCreatedResponse>.Success(
            new ProfileCreatedResponse("Profile created successfully.", profile.Id, user.Id, user.Role));
    }

    private static ApplicationError? Validate(CreateLocationManagerProfileRequest request)
    {
        return ProfileValidation.RequiredText(request.FullName, nameof(request.FullName), 200)
            ?? ProfileValidation.OptionalText(request.Iban, nameof(request.Iban), 100)
            ?? ProfileValidation.OptionalText(request.Bio, nameof(request.Bio), null)
            ?? ProfileValidation.NonNegative(request.YearsOfExperience, nameof(request.YearsOfExperience))
            ?? ProfileValidation.Percentage(request.CommissionPercentage, nameof(request.CommissionPercentage))
            ?? ProfileValidation.CityIds(request.CityIds, nameof(request.CityIds));
    }
}

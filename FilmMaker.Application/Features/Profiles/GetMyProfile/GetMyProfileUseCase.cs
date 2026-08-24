using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Profiles.GetMyProfile;

public sealed record LookupItemResponse(long Id, string Name);

public sealed record CurrentProfileResponse(
    string Message,
    long UserId,
    string Role,
    bool IsVerified,
    object Profile);

public sealed record AdminProfileResponse(
    long Id,
    string FullName);

public sealed record LocationManagerProfileResponse(
    long Id,
    string FullName,
    string? Iban,
    int? YearsOfExperience,
    decimal? CommissionPercentage,
    string? Bio,
    decimal? Rating,
    IReadOnlyList<LookupItemResponse> Cities);

public sealed record LocationOwnerProfileResponse(
    long Id,
    string FullName,
    string? Iban);

public sealed record ProductionCompanyProfileResponse(
    long Id,
    string ProductionCompanyName,
    LookupItemResponse Country,
    LookupItemResponse City,
    IReadOnlyList<LookupItemResponse> ProductionTypes,
    string? ProductionCompanyDescription,
    string? Website,
    string? Logo);

public sealed record ServiceProviderProfileResponse(
    long Id,
    string FullName,
    string? Iban,
    LookupItemResponse ServiceType,
    string? Description,
    decimal? StartingPrice,
    string? ProfileImage,
    IReadOnlyList<LookupItemResponse> Cities);

public sealed class GetMyProfileUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyProfileUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<CurrentProfileResponse>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                user => user.Id == _currentUserService.UserId && user.IsActive,
                cancellationToken);

        if (user is null)
        {
            return ApplicationResult<CurrentProfileResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Unauthorized, "Current user was not found or is inactive."));
        }

        return user.Role switch
        {
            UserRoles.Admin => await GetAdminProfileAsync(user.Id, user.Role, user.IsVerified, cancellationToken),
            UserRoles.LocationManager => await GetLocationManagerProfileAsync(user.Id, user.Role, user.IsVerified, cancellationToken),
            UserRoles.LocationOwner => await GetLocationOwnerProfileAsync(user.Id, user.Role, user.IsVerified, cancellationToken),
            UserRoles.ProductionCompany => await GetProductionCompanyProfileAsync(user.Id, user.Role, user.IsVerified, cancellationToken),
            UserRoles.ServiceProvider => await GetServiceProviderProfileAsync(user.Id, user.Role, user.IsVerified, cancellationToken),
            _ => ApplicationResult<CurrentProfileResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Forbidden, "Current user role is not supported."))
        };
    }

    private async Task<ApplicationResult<CurrentProfileResponse>> GetAdminProfileAsync(
        long userId,
        string role,
        bool isVerified,
        CancellationToken cancellationToken)
    {
        var profile = await _context.AdminProfiles
            .AsNoTracking()
            .Where(profile => profile.UserId == userId && profile.IsActive)
            .Select(profile => new AdminProfileResponse(profile.Id, profile.FullName))
            .FirstOrDefaultAsync(cancellationToken);

        return ToResult(userId, role, isVerified, profile);
    }

    private async Task<ApplicationResult<CurrentProfileResponse>> GetLocationManagerProfileAsync(
        long userId,
        string role,
        bool isVerified,
        CancellationToken cancellationToken)
    {
        var profile = await _context.LocationManagerProfiles
            .AsNoTracking()
            .Where(profile => profile.UserId == userId && profile.IsActive)
            .Select(profile => new LocationManagerProfileResponse(
                profile.Id,
                profile.FullName,
                profile.Iban,
                profile.YearsOfExperience,
                profile.CommissionPercentage,
                profile.Bio,
                profile.Rating,
                profile.LocationManagerCities
                    .Where(city => city.IsActive && city.City.IsActive)
                    .Select(city => new LookupItemResponse(city.City.Id, city.City.Name))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

        return ToResult(userId, role, isVerified, profile);
    }

    private async Task<ApplicationResult<CurrentProfileResponse>> GetLocationOwnerProfileAsync(
        long userId,
        string role,
        bool isVerified,
        CancellationToken cancellationToken)
    {
        var profile = await _context.LocationOwnerProfiles
            .AsNoTracking()
            .Where(profile => profile.UserId == userId && profile.IsActive)
            .Select(profile => new LocationOwnerProfileResponse(profile.Id, profile.FullName, profile.Iban))
            .FirstOrDefaultAsync(cancellationToken);

        return ToResult(userId, role, isVerified, profile);
    }

    private async Task<ApplicationResult<CurrentProfileResponse>> GetProductionCompanyProfileAsync(
        long userId,
        string role,
        bool isVerified,
        CancellationToken cancellationToken)
    {
        var profile = await _context.ProductionCompanyProfiles
            .AsNoTracking()
            .Where(profile => profile.UserId == userId && profile.IsActive)
            .Select(profile => new ProductionCompanyProfileResponse(
                profile.Id,
                profile.ProductionCompanyName,
                new LookupItemResponse(profile.Country.Id, profile.Country.Name),
                new LookupItemResponse(profile.City.Id, profile.City.Name),
                profile.ProductionCompanyProductionTypes
                    .Where(type => type.IsActive && type.ProjectType.IsActive)
                    .Select(type => new LookupItemResponse(type.ProjectType.Id, type.ProjectType.Name))
                    .ToList(),
                profile.ProductionCompanyDescription,
                profile.Website,
                profile.Logo))
            .FirstOrDefaultAsync(cancellationToken);

        return ToResult(userId, role, isVerified, profile);
    }

    private async Task<ApplicationResult<CurrentProfileResponse>> GetServiceProviderProfileAsync(
        long userId,
        string role,
        bool isVerified,
        CancellationToken cancellationToken)
    {
        var profile = await _context.ServiceProviderProfiles
            .AsNoTracking()
            .Where(profile => profile.UserId == userId && profile.IsActive)
            .Select(profile => new ServiceProviderProfileResponse(
                profile.Id,
                profile.FullName,
                profile.Iban,
                new LookupItemResponse(profile.ServiceType.Id, profile.ServiceType.Name),
                profile.Description,
                profile.StartingPrice,
                profile.ProfileImage,
                profile.ServiceProviderCities
                    .Where(city => city.IsActive && city.City.IsActive)
                    .Select(city => new LookupItemResponse(city.City.Id, city.City.Name))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

        return ToResult(userId, role, isVerified, profile);
    }

    private static ApplicationResult<CurrentProfileResponse> ToResult(
        long userId,
        string role,
        bool isVerified,
        object? profile)
    {
        if (profile is null)
        {
            return ApplicationResult<CurrentProfileResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Profile was not found for the current user."));
        }

        return ApplicationResult<CurrentProfileResponse>.Success(
            new CurrentProfileResponse("Profile retrieved successfully.", userId, role, isVerified, profile));
    }
}

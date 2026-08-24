using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Profiles.Admin.Create;
using FilmMaker.Application.Features.Profiles.Admin.Update;
using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.Application.Features.Profiles.Common;
using FilmMaker.Application.Features.Profiles.GetMyProfile;
using FilmMaker.Application.Features.Profiles.LocationManagers.Create;
using FilmMaker.Application.Features.Profiles.LocationManagers.Update;
using FilmMaker.Application.Features.Profiles.LocationOwners.Create;
using FilmMaker.Application.Features.Profiles.LocationOwners.Update;
using FilmMaker.Application.Features.Profiles.ProductionCompanies.Create;
using FilmMaker.Application.Features.Profiles.ProductionCompanies.Update;
using FilmMaker.Application.Features.Profiles.ServiceProviders.Create;
using FilmMaker.Application.Features.Profiles.ServiceProviders.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.Profiles;

[ApiController]
[Authorize]
[Route("api/profiles")]
public sealed class ProfilesController : ControllerBase
{
    private readonly CreateAdminProfileUseCase _createAdminProfile;
    private readonly CreateLocationManagerProfileUseCase _createLocationManagerProfile;
    private readonly CreateLocationOwnerProfileUseCase _createLocationOwnerProfile;
    private readonly CreateProductionCompanyProfileUseCase _createProductionCompanyProfile;
    private readonly CreateServiceProviderProfileUseCase _createServiceProviderProfile;
    private readonly GetMyProfileUseCase _getMyProfile;
    private readonly UpdateAdminProfileUseCase _updateAdminProfile;
    private readonly UpdateLocationManagerProfileUseCase _updateLocationManagerProfile;
    private readonly UpdateLocationOwnerProfileUseCase _updateLocationOwnerProfile;
    private readonly UpdateProductionCompanyProfileUseCase _updateProductionCompanyProfile;
    private readonly UpdateServiceProviderProfileUseCase _updateServiceProviderProfile;

    public ProfilesController(
        CreateAdminProfileUseCase createAdminProfile,
        CreateLocationManagerProfileUseCase createLocationManagerProfile,
        CreateLocationOwnerProfileUseCase createLocationOwnerProfile,
        CreateProductionCompanyProfileUseCase createProductionCompanyProfile,
        CreateServiceProviderProfileUseCase createServiceProviderProfile,
        GetMyProfileUseCase getMyProfile,
        UpdateAdminProfileUseCase updateAdminProfile,
        UpdateLocationManagerProfileUseCase updateLocationManagerProfile,
        UpdateLocationOwnerProfileUseCase updateLocationOwnerProfile,
        UpdateProductionCompanyProfileUseCase updateProductionCompanyProfile,
        UpdateServiceProviderProfileUseCase updateServiceProviderProfile)
    {
        _createAdminProfile = createAdminProfile;
        _createLocationManagerProfile = createLocationManagerProfile;
        _createLocationOwnerProfile = createLocationOwnerProfile;
        _createProductionCompanyProfile = createProductionCompanyProfile;
        _createServiceProviderProfile = createServiceProviderProfile;
        _getMyProfile = getMyProfile;
        _updateAdminProfile = updateAdminProfile;
        _updateLocationManagerProfile = updateLocationManagerProfile;
        _updateLocationOwnerProfile = updateLocationOwnerProfile;
        _updateProductionCompanyProfile = updateProductionCompanyProfile;
        _updateServiceProviderProfile = updateServiceProviderProfile;
    }

    [HttpGet("my-personal-profile")]
    public async Task<ActionResult<CurrentProfileResponse>> GetMyProfile(CancellationToken cancellationToken)
    {
        var result = await _getMyProfile.ExecuteAsync(cancellationToken);

        return ToActionResult(result);
    }

    [HttpPost("admin")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<ProfileCreatedResponse>> CreateAdminProfile(
        CreateAdminProfileRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createAdminProfile.ExecuteAsync(request, cancellationToken);

        return ToActionResult(result);
    }

    [HttpPost("create-location-manager")]
    [Authorize(Roles = UserRoles.LocationManager)]
    public async Task<ActionResult<ProfileCreatedResponse>> CreateLocationManagerProfile(
        CreateLocationManagerProfileRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createLocationManagerProfile.ExecuteAsync(request, cancellationToken);

        return ToActionResult(result);
    }

    [HttpPost("create-location-owner")]
    [Authorize(Roles = UserRoles.LocationOwner)]
    public async Task<ActionResult<ProfileCreatedResponse>> CreateLocationOwnerProfile(
        CreateLocationOwnerProfileRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createLocationOwnerProfile.ExecuteAsync(request, cancellationToken);

        return ToActionResult(result);
    }

    [HttpPost("create-production-company")]
    [Authorize(Roles = UserRoles.ProductionCompany)]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ProfileCreatedResponse>> CreateProductionCompanyProfile(
        [FromForm] CreateProductionCompanyProfileFormRequest request,
        CancellationToken cancellationToken)
    {
        var logoFile = request.LogoFile is null
            ? null
            : new AssetFile(
                request.LogoFile.OpenReadStream(),
                request.LogoFile.FileName,
                request.LogoFile.ContentType,
                request.LogoFile.Length);

        var result = await _createProductionCompanyProfile.ExecuteAsync(
            new CreateProductionCompanyProfileRequest(
                request.ProductionCompanyName,
                request.CountryId,
                request.CityId,
                request.ProductionTypeIds,
                request.ProductionCompanyDescription,
                request.Website,
                logoFile),
            cancellationToken);

        return ToActionResult(result);
    }

    [HttpPost("create-service-provider")]
    [Authorize(Roles = UserRoles.ServiceProvider)]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ProfileCreatedResponse>> CreateServiceProviderProfile(
        [FromForm] CreateServiceProviderProfileFormRequest request,
        CancellationToken cancellationToken)
    {
        var profileImageFile = request.ProfileImageFile is null
            ? null
            : new AssetFile(
                request.ProfileImageFile.OpenReadStream(),
                request.ProfileImageFile.FileName,
                request.ProfileImageFile.ContentType,
                request.ProfileImageFile.Length);

        var result = await _createServiceProviderProfile.ExecuteAsync(
            new CreateServiceProviderProfileRequest(
                request.FullName,
                request.Iban,
                request.ServiceTypeId,
                request.Description,
                request.StartingPrice,
                profileImageFile,
                request.CityIds),
            cancellationToken);

        return ToActionResult(result);
    }

    [HttpPut("update-admin")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<ProfileUpdatedResponse>> UpdateAdminProfile(
        UpdateAdminProfileRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _updateAdminProfile.ExecuteAsync(request, cancellationToken);

        return ToActionResult(result);
    }

    [HttpPut("update-location-manager")]
    [Authorize(Roles = UserRoles.LocationManager)]
    public async Task<ActionResult<ProfileUpdatedResponse>> UpdateLocationManagerProfile(
        UpdateLocationManagerProfileRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _updateLocationManagerProfile.ExecuteAsync(request, cancellationToken);

        return ToActionResult(result);
    }

    [HttpPut("update-location-owner")]
    [Authorize(Roles = UserRoles.LocationOwner)]
    public async Task<ActionResult<ProfileUpdatedResponse>> UpdateLocationOwnerProfile(
        UpdateLocationOwnerProfileRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _updateLocationOwnerProfile.ExecuteAsync(request, cancellationToken);

        return ToActionResult(result);
    }

    [HttpPut("update-production-company")]
    [Authorize(Roles = UserRoles.ProductionCompany)]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ProfileUpdatedResponse>> UpdateProductionCompanyProfile(
        [FromForm] UpdateProductionCompanyProfileFormRequest request,
        CancellationToken cancellationToken)
    {
        var logoFile = request.LogoFile is null
            ? null
            : new AssetFile(
                request.LogoFile.OpenReadStream(),
                request.LogoFile.FileName,
                request.LogoFile.ContentType,
                request.LogoFile.Length);

        var result = await _updateProductionCompanyProfile.ExecuteAsync(
            new UpdateProductionCompanyProfileRequest(
                request.ProductionCompanyName,
                request.CountryId,
                request.CityId,
                request.ProductionTypeIds,
                request.ProductionCompanyDescription,
                request.Website,
                logoFile),
            cancellationToken);

        return ToActionResult(result);
    }

    [HttpPut("update-service-provider")]
    [Authorize(Roles = UserRoles.ServiceProvider)]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ProfileUpdatedResponse>> UpdateServiceProviderProfile(
        [FromForm] UpdateServiceProviderProfileFormRequest request,
        CancellationToken cancellationToken)
    {
        var profileImageFile = request.ProfileImageFile is null
            ? null
            : new AssetFile(
                request.ProfileImageFile.OpenReadStream(),
                request.ProfileImageFile.FileName,
                request.ProfileImageFile.ContentType,
                request.ProfileImageFile.Length);

        var result = await _updateServiceProviderProfile.ExecuteAsync(
            new UpdateServiceProviderProfileRequest(
                request.FullName,
                request.Iban,
                request.ServiceTypeId,
                request.Description,
                request.StartingPrice,
                profileImageFile,
                request.CityIds),
            cancellationToken);

        return ToActionResult(result);
    }

    private ActionResult<T> ToActionResult<T>(
        ApplicationResult<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        var firstError = result.Errors[0];

        return firstError.Type switch
        {
            ApplicationErrorType.Unauthorized => Unauthorized(new { message = firstError.Message }),
            ApplicationErrorType.Forbidden => StatusCode(StatusCodes.Status403Forbidden, new { message = firstError.Message }),
            ApplicationErrorType.Conflict => Conflict(new { message = firstError.Message }),
            ApplicationErrorType.NotFound => NotFound(new { message = firstError.Message }),
            ApplicationErrorType.Validation => ToValidationProblem(result.Errors),
            _ => BadRequest(new { message = firstError.Message })
        };
    }

    private ActionResult ToValidationProblem(
        IReadOnlyList<ApplicationError> errors)
    {
        var validationErrors = errors
            .GroupBy(error => error.Field ?? string.Empty)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.Message).ToArray());

        return BadRequest(new
        {
            message = "Validation failed.",
            errors = validationErrors
        });
    }
}

public sealed class CreateProductionCompanyProfileFormRequest
{
    public string ProductionCompanyName { get; init; } = string.Empty;

    public long CountryId { get; init; }

    public long CityId { get; init; }

    public List<long> ProductionTypeIds { get; set; } = [];

    public string? ProductionCompanyDescription { get; init; }

    public string? Website { get; init; }

    public IFormFile? LogoFile { get; init; }
}

public sealed class UpdateProductionCompanyProfileFormRequest
{
    public string ProductionCompanyName { get; init; } = string.Empty;

    public long CountryId { get; init; }

    public long CityId { get; init; }

    public List<long> ProductionTypeIds { get; set; } = [];

    public string? ProductionCompanyDescription { get; init; }

    public string? Website { get; init; }

    public IFormFile? LogoFile { get; init; }
}

public sealed class CreateServiceProviderProfileFormRequest
{
    public string FullName { get; init; } = string.Empty;

    public string? Iban { get; init; }

    public long ServiceTypeId { get; init; }

    public string? Description { get; init; }

    public decimal? StartingPrice { get; init; }

    public IFormFile? ProfileImageFile { get; init; }

    public List<long> CityIds { get; set; } = [];
}

public sealed class UpdateServiceProviderProfileFormRequest
{
    public string FullName { get; init; } = string.Empty;

    public string? Iban { get; init; }

    public long ServiceTypeId { get; init; }

    public string? Description { get; init; }

    public decimal? StartingPrice { get; init; }

    public IFormFile? ProfileImageFile { get; init; }

    public List<long> CityIds { get; set; } = [];
}

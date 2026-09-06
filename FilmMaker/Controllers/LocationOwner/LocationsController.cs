using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.Locations.Archive;
using FilmMaker.Application.Features.LocationOwner.Locations.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Create;
using FilmMaker.Application.Features.LocationOwner.Locations.GetById;
using FilmMaker.Application.Features.LocationOwner.Locations.GetByBookingStatus;
using FilmMaker.Application.Features.LocationOwner.Locations.GetMine;
using FilmMaker.Application.Features.LocationOwner.Locations.Restore;
using FilmMaker.Application.Features.LocationOwner.Locations.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationOwner;

[ApiController]
[Authorize(Roles = UserRoles.LocationOwner)]
[Route("api/location-owner/locations")]
public sealed class LocationsController : ControllerBase
{
    private readonly CreateLocationUseCase _createLocation;
    private readonly UpdateLocationUseCase _updateLocation;
    private readonly ArchiveLocationUseCase _archiveLocation;
    private readonly RestoreLocationUseCase _restoreLocation;
    private readonly GetMyLocationsUseCase _getMyLocations;
    private readonly GetMyLocationByIdUseCase _getMyLocationById;
    private readonly GetMyLocationsByBookingStatusUseCase _getMyLocationsByBookingStatus;

    public LocationsController(
        CreateLocationUseCase createLocation,
        UpdateLocationUseCase updateLocation,
        ArchiveLocationUseCase archiveLocation,
        RestoreLocationUseCase restoreLocation,
        GetMyLocationsUseCase getMyLocations,
        GetMyLocationByIdUseCase getMyLocationById,
        GetMyLocationsByBookingStatusUseCase getMyLocationsByBookingStatus)
    {
        _createLocation = createLocation;
        _updateLocation = updateLocation;
        _archiveLocation = archiveLocation;
        _restoreLocation = restoreLocation;
        _getMyLocations = getMyLocations;
        _getMyLocationById = getMyLocationById;
        _getMyLocationsByBookingStatus = getMyLocationsByBookingStatus;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LocationSummaryResponse>>> GetMyLocations(
        [FromQuery] LocationListStatus status = LocationListStatus.Active,
        CancellationToken cancellationToken = default)
    {
        var result = await _getMyLocations.ExecuteAsync(status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("by-booking-status")]
    public async Task<ActionResult<IReadOnlyList<LocationSummaryResponse>>> GetMyLocationsByBookingStatus(
        [FromQuery] LocationBookingFilter status,
        CancellationToken cancellationToken)
    {
        var result = await _getMyLocationsByBookingStatus.ExecuteAsync(status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<LocationResponse>> GetLocation(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getMyLocationById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<LocationResponse>> CreateLocation(
        [FromForm] CreateLocationFormRequest request,
        CancellationToken cancellationToken)
    {
        var images = request.Images
            .Select(file => new AssetFile(file.OpenReadStream(), file.FileName, file.ContentType, file.Length))
            .ToList();

        var result = await _createLocation.ExecuteAsync(
            new CreateLocationRequest(
                request.LocationTypeId,
                request.CityId,
                request.Name,
                request.Description,
                request.Address,
                request.Latitude,
                request.Longitude,
                request.DailyPrice,
                request.HourlyPrice,
                request.IsThisLocationPublic,
                images),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return this.ToActionResult(result);
        }

        return CreatedAtAction(nameof(GetLocation), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<LocationResponse>> UpdateLocation(
        long id,
        UpdateLocationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _updateLocation.ExecuteAsync(id, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/archive")]
    public async Task<ActionResult<LocationStateResponse>> ArchiveLocation(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _archiveLocation.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/restore")]
    public async Task<ActionResult<LocationStateResponse>> RestoreLocation(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _restoreLocation.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }
}

public sealed class CreateLocationFormRequest
{
    public long LocationTypeId { get; init; }

    public long CityId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    public string? Address { get; init; }

    public decimal? Latitude { get; init; }

    public decimal? Longitude { get; init; }

    public decimal? DailyPrice { get; init; }

    public decimal? HourlyPrice { get; init; }

    public bool IsThisLocationPublic { get; init; }

    public List<IFormFile> Images { get; set; } = [];
}

using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Locations.Browse;
using FilmMaker.Application.Features.LocationManager.Locations.GetById;
using FilmMaker.Application.Features.ProductionCompany.Locations.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationManager;

[ApiController]
[Authorize(Roles = UserRoles.LocationManager)]
[Route("api/location-manager")]
public sealed class LocationManagerLocationsController : ControllerBase
{
    private readonly BrowseLocationsForProjectUseCase _browseLocationsForProject;
    private readonly GetLocationForManagerByIdUseCase _getLocationById;

    public LocationManagerLocationsController(
        BrowseLocationsForProjectUseCase browseLocationsForProject,
        GetLocationForManagerByIdUseCase getLocationById)
    {
        _browseLocationsForProject = browseLocationsForProject;
        _getLocationById = getLocationById;
    }

    [HttpGet("projects/{projectId:long}/locations")]
    public async Task<ActionResult<IReadOnlyList<LocationBrowseResponse>>> BrowseLocationsForProject(
        long projectId,
        [FromQuery] long? cityId,
        [FromQuery] long? countryId,
        [FromQuery] long? locationTypeId,
        [FromQuery] decimal? minDailyPrice,
        [FromQuery] decimal? maxDailyPrice,
        [FromQuery] decimal? minHourlyPrice,
        [FromQuery] decimal? maxHourlyPrice,
        [FromQuery] string? keyword,
        CancellationToken cancellationToken)
    {
        var result = await _browseLocationsForProject.ExecuteAsync(
            projectId,
            new BrowseLocationsForProjectFilter(
                cityId, countryId, locationTypeId,
                minDailyPrice, maxDailyPrice, minHourlyPrice, maxHourlyPrice,
                keyword),
            cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("locations/{id:long}")]
    public async Task<ActionResult<LocationBrowseDetailResponse>> GetLocation(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getLocationById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }
}

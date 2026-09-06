using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ProductionCompany.Locations.Browse;
using FilmMaker.Application.Features.ProductionCompany.Locations.Common;
using FilmMaker.Application.Features.ProductionCompany.Locations.GetById;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.ProductionCompany;

[ApiController]
[Authorize(Roles = UserRoles.ProductionCompany)]
[Route("api/production-company/locations")]
public sealed class ProductionCompanyLocationsController : ControllerBase
{
    private readonly BrowseLocationsUseCase _browseLocations;
    private readonly GetLocationForBrowsingByIdUseCase _getLocationById;

    public ProductionCompanyLocationsController(
        BrowseLocationsUseCase browseLocations,
        GetLocationForBrowsingByIdUseCase getLocationById)
    {
        _browseLocations = browseLocations;
        _getLocationById = getLocationById;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LocationBrowseResponse>>> BrowseLocations(
        [FromQuery] long? cityId,
        [FromQuery] long? countryId,
        [FromQuery] long? locationTypeId,
        [FromQuery] decimal? minDailyPrice,
        [FromQuery] decimal? maxDailyPrice,
        [FromQuery] string? keyword,
        CancellationToken cancellationToken)
    {
        var result = await _browseLocations.ExecuteAsync(
            new BrowseLocationsFilter(cityId, countryId, locationTypeId, minDailyPrice, maxDailyPrice, keyword),
            cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<LocationBrowseDetailResponse>> GetLocation(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getLocationById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }
}

using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ProductionCompany.LocationManagers.Browse;
using FilmMaker.Application.Features.ProductionCompany.LocationManagers.Common;
using FilmMaker.Application.Features.ProductionCompany.LocationManagers.GetById;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.ProductionCompany;

[ApiController]
[Authorize(Roles = UserRoles.ProductionCompany)]
[Route("api/production-company/location-managers")]
public sealed class ProductionCompanyLocationManagersController : ControllerBase
{
    private readonly BrowseLocationManagersUseCase _browseLocationManagers;
    private readonly GetLocationManagerByIdUseCase _getLocationManagerById;

    public ProductionCompanyLocationManagersController(
        BrowseLocationManagersUseCase browseLocationManagers,
        GetLocationManagerByIdUseCase getLocationManagerById)
    {
        _browseLocationManagers = browseLocationManagers;
        _getLocationManagerById = getLocationManagerById;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LocationManagerBrowseResponse>>> BrowseLocationManagers(
        [FromQuery] long? cityId,
        [FromQuery] decimal? minRating,
        [FromQuery] int? minYearsExperience,
        [FromQuery] string? keyword,
        CancellationToken cancellationToken)
    {
        var result = await _browseLocationManagers.ExecuteAsync(
            new BrowseLocationManagersFilter(cityId, minRating, minYearsExperience, keyword),
            cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<LocationManagerBrowseDetailResponse>> GetLocationManager(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getLocationManagerById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }
}

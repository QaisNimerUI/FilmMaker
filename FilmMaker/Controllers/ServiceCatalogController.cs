using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ServiceCatalog.Browse;
using FilmMaker.Application.Features.ServiceCatalog.Common;
using FilmMaker.Application.Features.ServiceCatalog.GetById;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers;

/// <summary>
/// Buyer-facing service catalog. One endpoint for both buyer roles - the authorization check is
/// identical, so there is no per-role split.
/// </summary>
[ApiController]
[Authorize(Roles = UserRoles.ProductionCompany + "," + UserRoles.LocationManager)]
[Route("api/services")]
public sealed class ServiceCatalogController : ControllerBase
{
    private readonly BrowseServiceCatalogUseCase _browse;
    private readonly GetCatalogServiceByIdUseCase _getById;

    public ServiceCatalogController(
        BrowseServiceCatalogUseCase browse,
        GetCatalogServiceByIdUseCase getById)
    {
        _browse = browse;
        _getById = getById;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ServiceCatalogSummaryResponse>>> Browse(
        [FromQuery] long? serviceTypeId,
        [FromQuery] long? cityId,
        [FromQuery] decimal? maxPrice,
        [FromQuery] string? keyword,
        CancellationToken cancellationToken)
    {
        var result = await _browse.ExecuteAsync(
            new ServiceCatalogFilter(serviceTypeId, cityId, maxPrice, keyword),
            cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ServiceCatalogDetailResponse>> GetService(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }
}

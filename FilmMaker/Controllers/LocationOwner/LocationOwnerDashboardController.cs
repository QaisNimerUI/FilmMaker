using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationOwner;

[ApiController]
[Authorize(Roles = UserRoles.LocationOwner)]
[Route("api/location-owner/dashboard")]
public sealed class LocationOwnerDashboardController : ControllerBase
{
    private readonly GetLocationOwnerDashboardCountsUseCase _getDashboardCounts;

    public LocationOwnerDashboardController(GetLocationOwnerDashboardCountsUseCase getDashboardCounts)
    {
        _getDashboardCounts = getDashboardCounts;
    }

    [HttpGet("counts")]
    public async Task<ActionResult<LocationOwnerDashboardCountsResponse>> GetCounts(
        CancellationToken cancellationToken)
    {
        var result = await _getDashboardCounts.ExecuteAsync(cancellationToken);

        return this.ToActionResult(result);
    }
}

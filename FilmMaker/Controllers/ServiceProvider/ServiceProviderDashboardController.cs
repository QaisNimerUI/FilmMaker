using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ServiceProvider.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.ServiceProvider;

[ApiController]
[Authorize(Roles = UserRoles.ServiceProvider)]
[Route("api/service-provider/dashboard")]
public sealed class ServiceProviderDashboardController : ControllerBase
{
    private readonly GetServiceProviderDashboardCountsUseCase _getCounts;

    public ServiceProviderDashboardController(GetServiceProviderDashboardCountsUseCase getCounts)
    {
        _getCounts = getCounts;
    }

    [HttpGet("counts")]
    public async Task<ActionResult<ServiceProviderDashboardCountsResponse>> GetCounts(
        CancellationToken cancellationToken)
    {
        var result = await _getCounts.ExecuteAsync(cancellationToken);

        return this.ToActionResult(result);
    }
}

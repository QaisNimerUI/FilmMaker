using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ProductionCompany.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.ProductionCompany;

[ApiController]
[Authorize(Roles = UserRoles.ProductionCompany)]
[Route("api/production-company/dashboard")]
public sealed class ProductionCompanyDashboardController : ControllerBase
{
    private readonly GetProductionCompanyDashboardCountsUseCase _getDashboardCounts;

    public ProductionCompanyDashboardController(GetProductionCompanyDashboardCountsUseCase getDashboardCounts)
    {
        _getDashboardCounts = getDashboardCounts;
    }

    [HttpGet("counts")]
    public async Task<ActionResult<ProductionCompanyDashboardCountsResponse>> GetCounts(
        CancellationToken cancellationToken)
    {
        var result = await _getDashboardCounts.ExecuteAsync(cancellationToken);

        return this.ToActionResult(result);
    }
}

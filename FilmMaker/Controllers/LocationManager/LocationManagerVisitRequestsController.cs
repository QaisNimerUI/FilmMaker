using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.VisitRequests.Create;
using FilmMaker.Application.Features.LocationManager.VisitRequests.GetForProject;
using FilmMaker.Application.Features.LocationManager.VisitRequests.GetMine;
using FilmMaker.Application.Features.ProductionCompany.VisitRequests.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationManager;

[ApiController]
[Authorize(Roles = UserRoles.LocationManager)]
[Route("api/location-manager")]
public sealed class LocationManagerVisitRequestsController : ControllerBase
{
    private readonly CreateVisitRequestForProjectUseCase _createForProject;
    private readonly GetProjectVisitRequestsUseCase _getForProject;
    private readonly GetMyVisitRequestsUseCase _getMine;

    public LocationManagerVisitRequestsController(
        CreateVisitRequestForProjectUseCase createForProject,
        GetProjectVisitRequestsUseCase getForProject,
        GetMyVisitRequestsUseCase getMine)
    {
        _createForProject = createForProject;
        _getForProject = getForProject;
        _getMine = getMine;
    }

    [HttpPost("projects/{projectId:long}/visit-requests")]
    public async Task<ActionResult<VisitRequestResponse>> CreateForProject(
        long projectId,
        CreateVisitRequestForProjectRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createForProject.ExecuteAsync(projectId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("projects/{projectId:long}/visit-requests")]
    public async Task<ActionResult<IReadOnlyList<VisitRequestSummaryResponse>>> GetForProject(
        long projectId,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getForProject.ExecuteAsync(projectId, status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("visit-requests")]
    public async Task<ActionResult<IReadOnlyList<VisitRequestSummaryResponse>>> GetMine(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getMine.ExecuteAsync(status, cancellationToken);

        return this.ToActionResult(result);
    }
}

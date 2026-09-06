using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.ServiceRequests.Create;
using FilmMaker.Application.Features.LocationManager.ServiceRequests.GetForProject;
using FilmMaker.Application.Features.LocationManager.ServiceRequests.GetMine;
using FilmMaker.Application.Features.ProductionCompany.ServiceRequests.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationManager;

[ApiController]
[Authorize(Roles = UserRoles.LocationManager)]
[Route("api/location-manager")]
public sealed class LocationManagerServiceRequestsController : ControllerBase
{
    private readonly CreateServiceRequestForProjectUseCase _createForProject;
    private readonly GetProjectServiceRequestsUseCase _getForProject;
    private readonly GetMyServiceRequestsUseCase _getMine;

    public LocationManagerServiceRequestsController(
        CreateServiceRequestForProjectUseCase createForProject,
        GetProjectServiceRequestsUseCase getForProject,
        GetMyServiceRequestsUseCase getMine)
    {
        _createForProject = createForProject;
        _getForProject = getForProject;
        _getMine = getMine;
    }

    [HttpPost("projects/{projectId:long}/service-requests")]
    public async Task<ActionResult<ServiceRequestResponse>> CreateForProject(
        long projectId,
        CreateServiceRequestForProjectRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createForProject.ExecuteAsync(projectId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("projects/{projectId:long}/service-requests")]
    public async Task<ActionResult<IReadOnlyList<ServiceRequestSummaryResponse>>> GetForProject(
        long projectId,
        CancellationToken cancellationToken)
    {
        var result = await _getForProject.ExecuteAsync(projectId, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("service-requests")]
    public async Task<ActionResult<IReadOnlyList<ServiceRequestSummaryResponse>>> GetMine(
        CancellationToken cancellationToken)
    {
        var result = await _getMine.ExecuteAsync(cancellationToken);

        return this.ToActionResult(result);
    }
}

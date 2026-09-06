using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.ManagementRequests.Cancel;
using FilmMaker.Application.Features.LocationManager.ManagementRequests.Common;
using FilmMaker.Application.Features.LocationManager.ManagementRequests.Create;
using FilmMaker.Application.Features.LocationManager.ManagementRequests.GetManagedLocations;
using FilmMaker.Application.Features.LocationManager.ManagementRequests.GetMine;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationManager;

[ApiController]
[Authorize(Roles = UserRoles.LocationManager)]
[Route("api/location-manager")]
public sealed class LocationManagerManagementRequestsController : ControllerBase
{
    private readonly RequestLocationManagementUseCase _create;
    private readonly GetMyManagementRequestsUseCase _getMine;
    private readonly CancelManagementRequestUseCase _cancel;
    private readonly GetManagedLocationsUseCase _getManagedLocations;

    public LocationManagerManagementRequestsController(
        RequestLocationManagementUseCase create,
        GetMyManagementRequestsUseCase getMine,
        CancelManagementRequestUseCase cancel,
        GetManagedLocationsUseCase getManagedLocations)
    {
        _create = create;
        _getMine = getMine;
        _cancel = cancel;
        _getManagedLocations = getManagedLocations;
    }

    [HttpPost("locations/{locationId:long}/management-requests")]
    public async Task<ActionResult<ManagementRequestResponse>> Create(
        long locationId,
        RequestLocationManagementRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _create.ExecuteAsync(locationId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("management-requests")]
    public async Task<ActionResult<IReadOnlyList<ManagementRequestSummaryResponse>>> GetMine(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getMine.ExecuteAsync(status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("management-requests/{id:long}/cancel")]
    public async Task<ActionResult<ManagementRequestStateResponse>> Cancel(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _cancel.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("managed-locations")]
    public async Task<ActionResult<IReadOnlyList<ManagedLocationResponse>>> GetManagedLocations(
        CancellationToken cancellationToken)
    {
        var result = await _getManagedLocations.ExecuteAsync(cancellationToken);

        return this.ToActionResult(result);
    }
}

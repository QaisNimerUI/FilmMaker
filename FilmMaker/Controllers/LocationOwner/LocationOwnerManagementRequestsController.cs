using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.ManagementRequests.Common;
using FilmMaker.Application.Features.LocationOwner.ManagementRequests.GetForOwner;
using FilmMaker.Application.Features.LocationOwner.ManagementRequests.Respond;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationOwner;

[ApiController]
[Authorize(Roles = UserRoles.LocationOwner)]
[Route("api/location-owner/management-requests")]
public sealed class LocationOwnerManagementRequestsController : ControllerBase
{
    private readonly GetLocationManagementRequestsUseCase _getForOwner;
    private readonly RespondToManagementRequestUseCase _respond;

    public LocationOwnerManagementRequestsController(
        GetLocationManagementRequestsUseCase getForOwner,
        RespondToManagementRequestUseCase respond)
    {
        _getForOwner = getForOwner;
        _respond = respond;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OwnerManagementRequestSummaryResponse>>> GetForOwner(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getForOwner.ExecuteAsync(status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/accept")]
    public async Task<ActionResult<OwnerManagementRequestResponse>> Accept(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _respond.ExecuteAsync(id, ManagementRequestDecision.Accept, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/reject")]
    public async Task<ActionResult<OwnerManagementRequestResponse>> Reject(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _respond.ExecuteAsync(id, ManagementRequestDecision.Reject, cancellationToken);

        return this.ToActionResult(result);
    }
}

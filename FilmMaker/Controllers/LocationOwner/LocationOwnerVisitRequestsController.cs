using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.VisitRequests.Common;
using FilmMaker.Application.Features.LocationOwner.VisitRequests.GetById;
using FilmMaker.Application.Features.LocationOwner.VisitRequests.GetForMyLocations;
using FilmMaker.Application.Features.LocationOwner.VisitRequests.Respond;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationOwner;

[ApiController]
[Authorize(Roles = UserRoles.LocationOwner)]
[Route("api/location-owner/visit-requests")]
public sealed class LocationOwnerVisitRequestsController : ControllerBase
{
    private readonly GetVisitRequestsForMyLocationsUseCase _getForMyLocations;
    private readonly GetVisitRequestForMyLocationByIdUseCase _getById;
    private readonly RespondToVisitRequestUseCase _respond;

    public LocationOwnerVisitRequestsController(
        GetVisitRequestsForMyLocationsUseCase getForMyLocations,
        GetVisitRequestForMyLocationByIdUseCase getById,
        RespondToVisitRequestUseCase respond)
    {
        _getForMyLocations = getForMyLocations;
        _getById = getById;
        _respond = respond;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OwnerVisitRequestSummaryResponse>>> GetForMyLocations(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getForMyLocations.ExecuteAsync(status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<OwnerVisitRequestResponse>> GetVisitRequest(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/accept")]
    public async Task<ActionResult<OwnerVisitRequestResponse>> Accept(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _respond.ExecuteAsync(id, VisitRequestDecision.Accept, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/reject")]
    public async Task<ActionResult<OwnerVisitRequestResponse>> Reject(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _respond.ExecuteAsync(id, VisitRequestDecision.Reject, cancellationToken);

        return this.ToActionResult(result);
    }
}

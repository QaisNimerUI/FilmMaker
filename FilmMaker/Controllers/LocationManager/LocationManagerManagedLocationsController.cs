using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.ManagedLocations.BookingRequests.GetForLocation;
using FilmMaker.Application.Features.LocationManager.ManagedLocations.BookingRequests.Respond;
using FilmMaker.Application.Features.LocationManager.ManagedLocations.VisitRequests.GetForLocation;
using FilmMaker.Application.Features.LocationManager.ManagedLocations.VisitRequests.Respond;
using FilmMaker.Application.Features.LocationOwner.BookingRequests.Common;
using FilmMaker.Application.Features.LocationOwner.VisitRequests.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationManager;

/// <summary>
/// Phase 7 Stage 3: a manager with an accepted management assignment for a location responds to
/// booking / visit requests on that location, on the owner's behalf.
/// </summary>
[ApiController]
[Authorize(Roles = UserRoles.LocationManager)]
[Route("api/location-manager/managed-locations/{locationId:long}")]
public sealed class LocationManagerManagedLocationsController : ControllerBase
{
    private readonly GetManagedLocationBookingRequestsUseCase _getBookingRequests;
    private readonly RespondToManagedBookingRequestUseCase _respondToBookingRequest;
    private readonly GetManagedLocationVisitRequestsUseCase _getVisitRequests;
    private readonly RespondToManagedVisitRequestUseCase _respondToVisitRequest;

    public LocationManagerManagedLocationsController(
        GetManagedLocationBookingRequestsUseCase getBookingRequests,
        RespondToManagedBookingRequestUseCase respondToBookingRequest,
        GetManagedLocationVisitRequestsUseCase getVisitRequests,
        RespondToManagedVisitRequestUseCase respondToVisitRequest)
    {
        _getBookingRequests = getBookingRequests;
        _respondToBookingRequest = respondToBookingRequest;
        _getVisitRequests = getVisitRequests;
        _respondToVisitRequest = respondToVisitRequest;
    }

    [HttpGet("booking-requests")]
    public async Task<ActionResult<IReadOnlyList<OwnerBookingRequestSummaryResponse>>> GetBookingRequests(
        long locationId,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getBookingRequests.ExecuteAsync(locationId, status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("booking-requests/{id:long}/accept")]
    public async Task<ActionResult<OwnerBookingRequestResponse>> AcceptBookingRequest(
        long locationId,
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _respondToBookingRequest.ExecuteAsync(
            locationId, id, ManagedBookingRequestDecision.Accept, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("booking-requests/{id:long}/reject")]
    public async Task<ActionResult<OwnerBookingRequestResponse>> RejectBookingRequest(
        long locationId,
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _respondToBookingRequest.ExecuteAsync(
            locationId, id, ManagedBookingRequestDecision.Reject, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("visit-requests")]
    public async Task<ActionResult<IReadOnlyList<OwnerVisitRequestSummaryResponse>>> GetVisitRequests(
        long locationId,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getVisitRequests.ExecuteAsync(locationId, status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("visit-requests/{id:long}/accept")]
    public async Task<ActionResult<OwnerVisitRequestResponse>> AcceptVisitRequest(
        long locationId,
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _respondToVisitRequest.ExecuteAsync(
            locationId, id, ManagedVisitRequestDecision.Accept, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("visit-requests/{id:long}/reject")]
    public async Task<ActionResult<OwnerVisitRequestResponse>> RejectVisitRequest(
        long locationId,
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _respondToVisitRequest.ExecuteAsync(
            locationId, id, ManagedVisitRequestDecision.Reject, cancellationToken);

        return this.ToActionResult(result);
    }
}

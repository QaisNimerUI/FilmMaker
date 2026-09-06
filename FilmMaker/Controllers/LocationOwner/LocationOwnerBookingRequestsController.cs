using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.BookingRequests.Common;
using FilmMaker.Application.Features.LocationOwner.BookingRequests.GetById;
using FilmMaker.Application.Features.LocationOwner.BookingRequests.GetForMyLocations;
using FilmMaker.Application.Features.LocationOwner.BookingRequests.Respond;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationOwner;

[ApiController]
[Authorize(Roles = UserRoles.LocationOwner)]
[Route("api/location-owner/booking-requests")]
public sealed class LocationOwnerBookingRequestsController : ControllerBase
{
    private readonly GetBookingRequestsForMyLocationsUseCase _getForMyLocations;
    private readonly GetBookingRequestForMyLocationByIdUseCase _getById;
    private readonly RespondToBookingRequestUseCase _respond;

    public LocationOwnerBookingRequestsController(
        GetBookingRequestsForMyLocationsUseCase getForMyLocations,
        GetBookingRequestForMyLocationByIdUseCase getById,
        RespondToBookingRequestUseCase respond)
    {
        _getForMyLocations = getForMyLocations;
        _getById = getById;
        _respond = respond;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OwnerBookingRequestSummaryResponse>>> GetForMyLocations(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getForMyLocations.ExecuteAsync(status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<OwnerBookingRequestResponse>> GetBookingRequest(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/accept")]
    public async Task<ActionResult<OwnerBookingRequestResponse>> Accept(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _respond.ExecuteAsync(id, BookingRequestDecision.Accept, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/reject")]
    public async Task<ActionResult<OwnerBookingRequestResponse>> Reject(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _respond.ExecuteAsync(id, BookingRequestDecision.Reject, cancellationToken);

        return this.ToActionResult(result);
    }
}

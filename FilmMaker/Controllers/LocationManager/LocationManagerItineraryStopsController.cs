using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Stops.Add;
using FilmMaker.Application.Features.LocationManager.Itineraries.Stops.Delete;
using FilmMaker.Application.Features.LocationManager.Itineraries.Stops.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationManager;

[ApiController]
[Authorize(Roles = UserRoles.LocationManager)]
[Route("api/location-manager/itineraries")]
public sealed class LocationManagerItineraryStopsController : ControllerBase
{
    private readonly AddItineraryStopUseCase _add;
    private readonly UpdateItineraryStopUseCase _update;
    private readonly DeleteItineraryStopUseCase _delete;

    public LocationManagerItineraryStopsController(
        AddItineraryStopUseCase add,
        UpdateItineraryStopUseCase update,
        DeleteItineraryStopUseCase delete)
    {
        _add = add;
        _update = update;
        _delete = delete;
    }

    [HttpPost("{itineraryId:long}/stops")]
    public async Task<ActionResult<ItineraryStopResponse>> Add(
        long itineraryId,
        AddItineraryStopRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _add.ExecuteAsync(itineraryId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPut("{itineraryId:long}/stops/{stopId:long}")]
    public async Task<ActionResult<ItineraryStopResponse>> Update(
        long itineraryId,
        long stopId,
        UpdateItineraryStopRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _update.ExecuteAsync(itineraryId, stopId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpDelete("{itineraryId:long}/stops/{stopId:long}")]
    public async Task<ActionResult<ItineraryStateResponse>> Delete(
        long itineraryId,
        long stopId,
        CancellationToken cancellationToken)
    {
        var result = await _delete.ExecuteAsync(itineraryId, stopId, cancellationToken);

        return this.ToActionResult(result);
    }
}

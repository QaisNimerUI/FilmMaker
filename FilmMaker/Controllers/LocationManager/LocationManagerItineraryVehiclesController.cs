using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Vehicles.Add;
using FilmMaker.Application.Features.LocationManager.Itineraries.Vehicles.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Vehicles.Delete;
using FilmMaker.Application.Features.LocationManager.Itineraries.Vehicles.GetList;
using FilmMaker.Application.Features.LocationManager.Itineraries.Vehicles.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationManager;

[ApiController]
[Authorize(Roles = UserRoles.LocationManager)]
[Route("api/location-manager/itineraries")]
public sealed class LocationManagerItineraryVehiclesController : ControllerBase
{
    private readonly AddVehicleUseCase _add;
    private readonly GetVehiclesUseCase _getList;
    private readonly UpdateVehicleUseCase _update;
    private readonly DeleteVehicleUseCase _delete;

    public LocationManagerItineraryVehiclesController(
        AddVehicleUseCase add,
        GetVehiclesUseCase getList,
        UpdateVehicleUseCase update,
        DeleteVehicleUseCase delete)
    {
        _add = add;
        _getList = getList;
        _update = update;
        _delete = delete;
    }

    [HttpPost("{itineraryId:long}/vehicles")]
    public async Task<ActionResult<VehicleResponse>> Add(
        long itineraryId,
        AddVehicleRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _add.ExecuteAsync(itineraryId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{itineraryId:long}/vehicles")]
    public async Task<ActionResult<IReadOnlyList<VehicleResponse>>> GetList(
        long itineraryId,
        CancellationToken cancellationToken)
    {
        var result = await _getList.ExecuteAsync(itineraryId, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPut("{itineraryId:long}/vehicles/{vehicleId:long}")]
    public async Task<ActionResult<VehicleResponse>> Update(
        long itineraryId,
        long vehicleId,
        UpdateVehicleRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _update.ExecuteAsync(itineraryId, vehicleId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpDelete("{itineraryId:long}/vehicles/{vehicleId:long}")]
    public async Task<ActionResult<ItineraryStateResponse>> Delete(
        long itineraryId,
        long vehicleId,
        CancellationToken cancellationToken)
    {
        var result = await _delete.ExecuteAsync(itineraryId, vehicleId, cancellationToken);

        return this.ToActionResult(result);
    }
}

using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Drivers.Add;
using FilmMaker.Application.Features.LocationManager.Itineraries.Drivers.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Drivers.Delete;
using FilmMaker.Application.Features.LocationManager.Itineraries.Drivers.GetList;
using FilmMaker.Application.Features.LocationManager.Itineraries.Drivers.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationManager;

[ApiController]
[Authorize(Roles = UserRoles.LocationManager)]
[Route("api/location-manager/itineraries")]
public sealed class LocationManagerItineraryDriversController : ControllerBase
{
    private readonly AddDriverUseCase _add;
    private readonly GetDriversUseCase _getList;
    private readonly UpdateDriverUseCase _update;
    private readonly DeleteDriverUseCase _delete;

    public LocationManagerItineraryDriversController(
        AddDriverUseCase add,
        GetDriversUseCase getList,
        UpdateDriverUseCase update,
        DeleteDriverUseCase delete)
    {
        _add = add;
        _getList = getList;
        _update = update;
        _delete = delete;
    }

    [HttpPost("{itineraryId:long}/drivers")]
    public async Task<ActionResult<DriverResponse>> Add(
        long itineraryId,
        AddDriverRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _add.ExecuteAsync(itineraryId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{itineraryId:long}/drivers")]
    public async Task<ActionResult<IReadOnlyList<DriverResponse>>> GetList(
        long itineraryId,
        CancellationToken cancellationToken)
    {
        var result = await _getList.ExecuteAsync(itineraryId, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPut("{itineraryId:long}/drivers/{driverId:long}")]
    public async Task<ActionResult<DriverResponse>> Update(
        long itineraryId,
        long driverId,
        UpdateDriverRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _update.ExecuteAsync(itineraryId, driverId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpDelete("{itineraryId:long}/drivers/{driverId:long}")]
    public async Task<ActionResult<ItineraryStateResponse>> Delete(
        long itineraryId,
        long driverId,
        CancellationToken cancellationToken)
    {
        var result = await _delete.ExecuteAsync(itineraryId, driverId, cancellationToken);

        return this.ToActionResult(result);
    }
}

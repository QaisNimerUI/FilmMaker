using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Create;
using FilmMaker.Application.Features.LocationManager.Itineraries.Delete;
using FilmMaker.Application.Features.LocationManager.Itineraries.Export;
using FilmMaker.Application.Features.LocationManager.Itineraries.GetById;
using FilmMaker.Application.Features.LocationManager.Itineraries.GetMine;
using FilmMaker.Application.Features.LocationManager.Itineraries.Map;
using FilmMaker.Application.Features.LocationManager.Itineraries.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationManager;

[ApiController]
[Authorize(Roles = UserRoles.LocationManager)]
[Route("api/location-manager")]
public sealed class LocationManagerItinerariesController : ControllerBase
{
    private readonly CreateItineraryUseCase _create;
    private readonly GetMyItinerariesUseCase _getMine;
    private readonly GetMyItineraryByIdUseCase _getById;
    private readonly UpdateItineraryUseCase _update;
    private readonly DeleteItineraryUseCase _delete;
    private readonly GetItineraryMapUseCase _getMap;
    private readonly ExportItineraryUseCase _export;

    public LocationManagerItinerariesController(
        CreateItineraryUseCase create,
        GetMyItinerariesUseCase getMine,
        GetMyItineraryByIdUseCase getById,
        UpdateItineraryUseCase update,
        DeleteItineraryUseCase delete,
        GetItineraryMapUseCase getMap,
        ExportItineraryUseCase export)
    {
        _create = create;
        _getMine = getMine;
        _getById = getById;
        _update = update;
        _delete = delete;
        _getMap = getMap;
        _export = export;
    }

    [HttpPost("projects/{projectId:long}/itineraries")]
    public async Task<ActionResult<ItineraryResponse>> Create(
        long projectId,
        CreateItineraryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _create.ExecuteAsync(projectId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("itineraries")]
    public async Task<ActionResult<IReadOnlyList<ItinerarySummaryResponse>>> GetMine(
        [FromQuery] long? projectId,
        CancellationToken cancellationToken)
    {
        var result = await _getMine.ExecuteAsync(projectId, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("itineraries/{id:long}")]
    public async Task<ActionResult<ItineraryResponse>> GetItinerary(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPut("itineraries/{id:long}")]
    public async Task<ActionResult<ItineraryResponse>> Update(
        long id,
        UpdateItineraryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _update.ExecuteAsync(id, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpDelete("itineraries/{id:long}")]
    public async Task<ActionResult<ItineraryStateResponse>> Delete(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _delete.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("itineraries/{id:long}/map")]
    public async Task<ActionResult<ItineraryMapResponse>> GetMap(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getMap.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("itineraries/{id:long}/export")]
    public async Task<IActionResult> Export(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _export.ExecuteAsync(id, cancellationToken);

        if (!result.IsSuccess)
        {
            return this.ToActionResult(result).Result!;
        }

        return File(result.Value!.Content, "application/pdf", result.Value.FileName);
    }
}

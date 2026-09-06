using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.Locations.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Media.Add;
using FilmMaker.Application.Features.LocationOwner.Locations.Media.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Media.Delete;
using FilmMaker.Application.Features.LocationOwner.Locations.Media.GetForLocation;
using FilmMaker.Application.Features.LocationOwner.Locations.Media.SetPrimary;
using FilmMaker.Application.Features.LocationOwner.Locations.Media.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationOwner;

[ApiController]
[Authorize(Roles = UserRoles.LocationOwner)]
[Route("api/location-owner/locations/{locationId:long}/media")]
public sealed class LocationMediaController : ControllerBase
{
    private readonly AddLocationMediaUseCase _addLocationMedia;
    private readonly GetLocationMediaUseCase _getLocationMedia;
    private readonly UpdateLocationMediaUseCase _updateLocationMedia;
    private readonly SetPrimaryLocationMediaUseCase _setPrimaryLocationMedia;
    private readonly DeleteLocationMediaUseCase _deleteLocationMedia;

    public LocationMediaController(
        AddLocationMediaUseCase addLocationMedia,
        GetLocationMediaUseCase getLocationMedia,
        UpdateLocationMediaUseCase updateLocationMedia,
        SetPrimaryLocationMediaUseCase setPrimaryLocationMedia,
        DeleteLocationMediaUseCase deleteLocationMedia)
    {
        _addLocationMedia = addLocationMedia;
        _getLocationMedia = getLocationMedia;
        _updateLocationMedia = updateLocationMedia;
        _setPrimaryLocationMedia = setPrimaryLocationMedia;
        _deleteLocationMedia = deleteLocationMedia;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LocationMediaResponse>>> GetMedia(
        long locationId,
        CancellationToken cancellationToken)
    {
        var result = await _getLocationMedia.ExecuteAsync(locationId, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<LocationMediaResponse>> AddMedia(
        long locationId,
        [FromForm] AddLocationMediaFormRequest request,
        CancellationToken cancellationToken)
    {
        if (request.File is null)
        {
            return BadRequest(new { message = "A media file is required.", errors = new { file = new[] { "A media file is required." } } });
        }

        var assetFile = new AssetFile(
            request.File.OpenReadStream(),
            request.File.FileName,
            request.File.ContentType,
            request.File.Length);

        var result = await _addLocationMedia.ExecuteAsync(
            locationId,
            new AddLocationMediaRequest(assetFile, request.IsPrimary, request.DisplayOrder),
            cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPut("{mediaId:long}")]
    public async Task<ActionResult<LocationMediaResponse>> UpdateMedia(
        long locationId,
        long mediaId,
        UpdateLocationMediaRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _updateLocationMedia.ExecuteAsync(locationId, mediaId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{mediaId:long}/set-primary")]
    public async Task<ActionResult<LocationMediaResponse>> SetPrimary(
        long locationId,
        long mediaId,
        CancellationToken cancellationToken)
    {
        var result = await _setPrimaryLocationMedia.ExecuteAsync(locationId, mediaId, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpDelete("{mediaId:long}")]
    public async Task<ActionResult<LocationStateResponse>> DeleteMedia(
        long locationId,
        long mediaId,
        CancellationToken cancellationToken)
    {
        var result = await _deleteLocationMedia.ExecuteAsync(locationId, mediaId, cancellationToken);

        return this.ToActionResult(result);
    }
}

public sealed class AddLocationMediaFormRequest
{
    public IFormFile? File { get; init; }

    public bool? IsPrimary { get; init; }

    public int? DisplayOrder { get; init; }
}

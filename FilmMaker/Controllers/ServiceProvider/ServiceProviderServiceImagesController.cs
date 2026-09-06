using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ServiceProvider.Services.Common;
using FilmMaker.Application.Features.ServiceProvider.Services.Images.Add;
using FilmMaker.Application.Features.ServiceProvider.Services.Images.Delete;
using FilmMaker.Application.Features.ServiceProvider.Services.Images.GetForService;
using FilmMaker.Application.Features.ServiceProvider.Services.Images.SetPrimary;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.ServiceProvider;

[ApiController]
[Authorize(Roles = UserRoles.ServiceProvider)]
[Route("api/service-provider/services/{serviceId:long}/images")]
public sealed class ServiceProviderServiceImagesController : ControllerBase
{
    private readonly AddServiceImageUseCase _add;
    private readonly GetServiceImagesUseCase _getForService;
    private readonly SetPrimaryServiceImageUseCase _setPrimary;
    private readonly DeleteServiceImageUseCase _delete;

    public ServiceProviderServiceImagesController(
        AddServiceImageUseCase add,
        GetServiceImagesUseCase getForService,
        SetPrimaryServiceImageUseCase setPrimary,
        DeleteServiceImageUseCase delete)
    {
        _add = add;
        _getForService = getForService;
        _setPrimary = setPrimary;
        _delete = delete;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ServiceImageResponse>>> GetImages(
        long serviceId,
        CancellationToken cancellationToken)
    {
        var result = await _getForService.ExecuteAsync(serviceId, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ServiceImageResponse>> AddImage(
        long serviceId,
        [FromForm] AddServiceImageFormRequest request,
        CancellationToken cancellationToken)
    {
        if (request.File is null)
        {
            return BadRequest(new { message = "An image file is required.", errors = new { file = new[] { "An image file is required." } } });
        }

        var assetFile = new AssetFile(
            request.File.OpenReadStream(),
            request.File.FileName,
            request.File.ContentType,
            request.File.Length);

        var result = await _add.ExecuteAsync(
            serviceId,
            new AddServiceImageRequest(assetFile, request.IsPrimary, request.DisplayOrder),
            cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{imageId:long}/set-primary")]
    public async Task<ActionResult<ServiceImageResponse>> SetPrimary(
        long serviceId,
        long imageId,
        CancellationToken cancellationToken)
    {
        var result = await _setPrimary.ExecuteAsync(serviceId, imageId, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpDelete("{imageId:long}")]
    public async Task<ActionResult<ServiceStateResponse>> DeleteImage(
        long serviceId,
        long imageId,
        CancellationToken cancellationToken)
    {
        var result = await _delete.ExecuteAsync(serviceId, imageId, cancellationToken);

        return this.ToActionResult(result);
    }
}

public sealed class AddServiceImageFormRequest
{
    public IFormFile? File { get; init; }

    public bool? IsPrimary { get; init; }

    public int? DisplayOrder { get; init; }
}

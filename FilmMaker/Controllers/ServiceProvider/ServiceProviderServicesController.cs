using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ServiceProvider.Services.Common;
using FilmMaker.Application.Features.ServiceProvider.Services.Create;
using FilmMaker.Application.Features.ServiceProvider.Services.Delete;
using FilmMaker.Application.Features.ServiceProvider.Services.GetById;
using FilmMaker.Application.Features.ServiceProvider.Services.GetMine;
using FilmMaker.Application.Features.ServiceProvider.Services.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.ServiceProvider;

[ApiController]
[Authorize(Roles = UserRoles.ServiceProvider)]
[Route("api/service-provider/services")]
public sealed class ServiceProviderServicesController : ControllerBase
{
    private readonly CreateServiceUseCase _create;
    private readonly GetMyServicesUseCase _getMine;
    private readonly GetMyServiceByIdUseCase _getById;
    private readonly UpdateServiceUseCase _update;
    private readonly DeleteServiceUseCase _delete;

    public ServiceProviderServicesController(
        CreateServiceUseCase create,
        GetMyServicesUseCase getMine,
        GetMyServiceByIdUseCase getById,
        UpdateServiceUseCase update,
        DeleteServiceUseCase delete)
    {
        _create = create;
        _getMine = getMine;
        _getById = getById;
        _update = update;
        _delete = delete;
    }

    [HttpPost]
    public async Task<ActionResult<ServiceResponse>> Create(
        CreateServiceRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _create.ExecuteAsync(request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ServiceSummaryResponse>>> GetMine(
        CancellationToken cancellationToken)
    {
        var result = await _getMine.ExecuteAsync(cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ServiceResponse>> GetService(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<ServiceResponse>> Update(
        long id,
        UpdateServiceRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _update.ExecuteAsync(id, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpDelete("{id:long}")]
    public async Task<ActionResult<ServiceStateResponse>> Delete(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _delete.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }
}

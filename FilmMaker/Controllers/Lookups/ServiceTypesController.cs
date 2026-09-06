using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Lookups.Common;
using FilmMaker.Application.Features.Lookups.ServiceTypes.Common;
using FilmMaker.Application.Features.Lookups.ServiceTypes.Create;
using FilmMaker.Application.Features.Lookups.ServiceTypes.Deactivate;
using FilmMaker.Application.Features.Lookups.ServiceTypes.GetAll;
using FilmMaker.Application.Features.Lookups.ServiceTypes.GetById;
using FilmMaker.Application.Features.Lookups.ServiceTypes.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.Lookups;

[ApiController]
[Route("api/lookups/service-types")]
public sealed class ServiceTypesController : ControllerBase
{
    private readonly GetServiceTypesUseCase _getServiceTypes;
    private readonly GetServiceTypeByIdUseCase _getServiceTypeById;
    private readonly CreateServiceTypeUseCase _createServiceType;
    private readonly UpdateServiceTypeUseCase _updateServiceType;
    private readonly DeactivateServiceTypeUseCase _deactivateServiceType;

    public ServiceTypesController(
        GetServiceTypesUseCase getServiceTypes,
        GetServiceTypeByIdUseCase getServiceTypeById,
        CreateServiceTypeUseCase createServiceType,
        UpdateServiceTypeUseCase updateServiceType,
        DeactivateServiceTypeUseCase deactivateServiceType)
    {
        _getServiceTypes = getServiceTypes;
        _getServiceTypeById = getServiceTypeById;
        _createServiceType = createServiceType;
        _updateServiceType = updateServiceType;
        _deactivateServiceType = deactivateServiceType;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<ServiceTypeResponse>>> GetServiceTypes(
        CancellationToken cancellationToken)
    {
        var serviceTypes = await _getServiceTypes.ExecuteAsync(cancellationToken);

        return Ok(serviceTypes);
    }

    [HttpGet("{id:long}")]
    [AllowAnonymous]
    public async Task<ActionResult<ServiceTypeResponse>> GetServiceType(
        long id,
        CancellationToken cancellationToken)
    {
        var serviceType = await _getServiceTypeById.ExecuteAsync(id, cancellationToken);

        return serviceType is null ? NotFound() : Ok(serviceType);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<ServiceTypeResponse>> CreateServiceType(
        CreateServiceTypeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createServiceType.ExecuteAsync(request, cancellationToken);

        if (!result.IsSuccess)
        {
            return ToActionResult(result);
        }

        return CreatedAtAction(
            nameof(GetServiceType),
            new { id = result.Value!.Id },
            result.Value);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<ServiceTypeResponse>> UpdateServiceType(
        long id,
        UpdateServiceTypeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _updateServiceType.ExecuteAsync(id, request, cancellationToken);

        return ToActionResult(result);
    }

    [HttpDelete("{id:long}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<LookupDeactivatedResponse>> DeactivateServiceType(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _deactivateServiceType.ExecuteAsync(id, cancellationToken);

        return ToActionResult(result);
    }

    private ActionResult<T> ToActionResult<T>(ApplicationResult<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        var firstError = result.Errors[0];

        return firstError.Type switch
        {
            ApplicationErrorType.Conflict => Conflict(new { firstError.Message }),
            ApplicationErrorType.NotFound => NotFound(new { firstError.Message }),
            ApplicationErrorType.Validation => ToValidationProblem(result.Errors),
            _ => BadRequest(new { firstError.Message })
        };
    }

    private ActionResult ToValidationProblem(IReadOnlyList<ApplicationError> errors)
    {
        foreach (var error in errors)
        {
            ModelState.AddModelError(error.Field ?? string.Empty, error.Message);
        }

        return ValidationProblem(ModelState);
    }
}

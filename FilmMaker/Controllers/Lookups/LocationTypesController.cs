using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Lookups.Common;
using FilmMaker.Application.Features.Lookups.LocationTypes.Common;
using FilmMaker.Application.Features.Lookups.LocationTypes.Create;
using FilmMaker.Application.Features.Lookups.LocationTypes.Deactivate;
using FilmMaker.Application.Features.Lookups.LocationTypes.GetAll;
using FilmMaker.Application.Features.Lookups.LocationTypes.GetById;
using FilmMaker.Application.Features.Lookups.LocationTypes.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.Lookups;

[ApiController]
[Route("api/lookups/location-types")]
public sealed class LocationTypesController : ControllerBase
{
    private readonly GetLocationTypesUseCase _getLocationTypes;
    private readonly GetLocationTypeByIdUseCase _getLocationTypeById;
    private readonly CreateLocationTypeUseCase _createLocationType;
    private readonly UpdateLocationTypeUseCase _updateLocationType;
    private readonly DeactivateLocationTypeUseCase _deactivateLocationType;

    public LocationTypesController(
        GetLocationTypesUseCase getLocationTypes,
        GetLocationTypeByIdUseCase getLocationTypeById,
        CreateLocationTypeUseCase createLocationType,
        UpdateLocationTypeUseCase updateLocationType,
        DeactivateLocationTypeUseCase deactivateLocationType)
    {
        _getLocationTypes = getLocationTypes;
        _getLocationTypeById = getLocationTypeById;
        _createLocationType = createLocationType;
        _updateLocationType = updateLocationType;
        _deactivateLocationType = deactivateLocationType;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<LocationTypeResponse>>> GetLocationTypes(
        CancellationToken cancellationToken)
    {
        var locationTypes = await _getLocationTypes.ExecuteAsync(cancellationToken);

        return Ok(locationTypes);
    }

    [HttpGet("{id:long}")]
    [AllowAnonymous]
    public async Task<ActionResult<LocationTypeResponse>> GetLocationType(
        long id,
        CancellationToken cancellationToken)
    {
        var locationType = await _getLocationTypeById.ExecuteAsync(id, cancellationToken);

        return locationType is null ? NotFound() : Ok(locationType);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<LocationTypeResponse>> CreateLocationType(
        CreateLocationTypeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createLocationType.ExecuteAsync(request, cancellationToken);

        if (!result.IsSuccess)
        {
            return ToActionResult(result);
        }

        return CreatedAtAction(
            nameof(GetLocationType),
            new { id = result.Value!.Id },
            result.Value);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<LocationTypeResponse>> UpdateLocationType(
        long id,
        UpdateLocationTypeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _updateLocationType.ExecuteAsync(id, request, cancellationToken);

        return ToActionResult(result);
    }

    [HttpDelete("{id:long}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<LookupDeactivatedResponse>> DeactivateLocationType(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _deactivateLocationType.ExecuteAsync(id, cancellationToken);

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

using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Lookups.Cities.Common;
using FilmMaker.Application.Features.Lookups.Cities.Create;
using FilmMaker.Application.Features.Lookups.Cities.Deactivate;
using FilmMaker.Application.Features.Lookups.Cities.GetAll;
using FilmMaker.Application.Features.Lookups.Cities.GetById;
using FilmMaker.Application.Features.Lookups.Cities.Update;
using FilmMaker.Application.Features.Lookups.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.Lookups;

[ApiController]
[Route("api/lookups/cities")]
public sealed class CitiesController : ControllerBase
{
    private readonly GetCitiesUseCase _getCities;
    private readonly GetCityByIdUseCase _getCityById;
    private readonly CreateCityUseCase _createCity;
    private readonly UpdateCityUseCase _updateCity;
    private readonly DeactivateCityUseCase _deactivateCity;

    public CitiesController(
        GetCitiesUseCase getCities,
        GetCityByIdUseCase getCityById,
        CreateCityUseCase createCity,
        UpdateCityUseCase updateCity,
        DeactivateCityUseCase deactivateCity)
    {
        _getCities = getCities;
        _getCityById = getCityById;
        _createCity = createCity;
        _updateCity = updateCity;
        _deactivateCity = deactivateCity;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<CityResponse>>> GetCities(
        [FromQuery] long? countryId,
        CancellationToken cancellationToken)
    {
        var cities = await _getCities.ExecuteAsync(countryId, cancellationToken);

        return Ok(cities);
    }

    [HttpGet("{id:long}")]
    [AllowAnonymous]
    public async Task<ActionResult<CityResponse>> GetCity(
        long id,
        CancellationToken cancellationToken)
    {
        var city = await _getCityById.ExecuteAsync(id, cancellationToken);

        return city is null ? NotFound() : Ok(city);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<CityResponse>> CreateCity(
        CreateCityRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createCity.ExecuteAsync(request, cancellationToken);

        if (!result.IsSuccess)
        {
            return ToActionResult(result);
        }

        return CreatedAtAction(
            nameof(GetCity),
            new { id = result.Value!.Id },
            result.Value);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<CityResponse>> UpdateCity(
        long id,
        UpdateCityRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _updateCity.ExecuteAsync(id, request, cancellationToken);

        return ToActionResult(result);
    }

    [HttpDelete("{id:long}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<LookupDeactivatedResponse>> DeactivateCity(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _deactivateCity.ExecuteAsync(id, cancellationToken);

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

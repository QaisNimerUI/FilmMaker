using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Lookups.Countries.Common;
using FilmMaker.Application.Features.Lookups.Countries.Create;
using FilmMaker.Application.Features.Lookups.Countries.Deactivate;
using FilmMaker.Application.Features.Lookups.Countries.GetAll;
using FilmMaker.Application.Features.Lookups.Countries.GetById;
using FilmMaker.Application.Features.Lookups.Countries.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.Lookups;

[ApiController]
[Route("api/lookups/countries")]
public sealed class CountriesController : ControllerBase
{
    private readonly GetCountriesUseCase _getCountries;
    private readonly GetCountryByIdUseCase _getCountryById;
    private readonly CreateCountryUseCase _createCountry;
    private readonly UpdateCountryUseCase _updateCountry;
    private readonly DeactivateCountryUseCase _deactivateCountry;

    public CountriesController(
        GetCountriesUseCase getCountries,
        GetCountryByIdUseCase getCountryById,
        CreateCountryUseCase createCountry,
        UpdateCountryUseCase updateCountry,
        DeactivateCountryUseCase deactivateCountry)
    {
        _getCountries = getCountries;
        _getCountryById = getCountryById;
        _createCountry = createCountry;
        _updateCountry = updateCountry;
        _deactivateCountry = deactivateCountry;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<CountryResponse>>> GetCountries(
        CancellationToken cancellationToken)
    {
        var countries = await _getCountries.ExecuteAsync(cancellationToken);

        return Ok(countries);
    }

    [HttpGet("{id:long}")]
    [AllowAnonymous]
    public async Task<ActionResult<CountryResponse>> GetCountry(
        long id,
        CancellationToken cancellationToken)
    {
        var country = await _getCountryById.ExecuteAsync(id, cancellationToken);

        return country is null ? NotFound() : Ok(country);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<CountryResponse>> CreateCountry(
        CreateCountryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createCountry.ExecuteAsync(request, cancellationToken);

        if (!result.IsSuccess)
        {
            return ToCountryActionResult(result);
        }

        return CreatedAtAction(
            nameof(GetCountry),
            new { id = result.Value!.Id },
            result.Value);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<CountryResponse>> UpdateCountry(
        long id,
        UpdateCountryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _updateCountry.ExecuteAsync(id, request, cancellationToken);

        return ToCountryActionResult(result);
    }

    [HttpDelete("{id:long}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> DeactivateCountry(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _deactivateCountry.ExecuteAsync(id, cancellationToken);

        if (result.IsSuccess)
        {
            return NoContent();
        }

        var firstError = result.Errors[0];

        return firstError.Type switch
        {
            ApplicationErrorType.NotFound => NotFound(new { firstError.Message }),
            ApplicationErrorType.Validation => ToValidationProblem(result.Errors),
            _ => BadRequest(new { firstError.Message })
        };
    }

    private ActionResult<CountryResponse> ToCountryActionResult(
        ApplicationResult<CountryResponse> result)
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

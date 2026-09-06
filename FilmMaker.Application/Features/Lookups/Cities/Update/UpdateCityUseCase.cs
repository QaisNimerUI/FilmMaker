using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Cities.Common;
using FilmMaker.Application.Features.Lookups.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.Cities.Update;

/// <summary>
/// Partial update: only the fields present in the request are changed. A field left out (or sent
/// as <c>null</c>) keeps its current value.
/// </summary>
public sealed record UpdateCityRequest(long? CountryId, string? Name);

public sealed class UpdateCityUseCase
{
    private readonly IFilmMakerDbContext _context;

    public UpdateCityUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<CityResponse>> ExecuteAsync(
        long id,
        UpdateCityRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Name is not null)
        {
            var validationError = LookupValidation.Name(request.Name, "City");
            if (validationError is not null)
            {
                return ApplicationResult<CityResponse>.Failure(validationError);
            }
        }

        var city = await _context.Cities
            .FirstOrDefaultAsync(city => city.Id == id && city.IsActive, cancellationToken);

        if (city is null)
        {
            return ApplicationResult<CityResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "City was not found or is inactive."));
        }

        if (request.CountryId is not null)
        {
            var countryActive = await _context.Countries
                .AnyAsync(country => country.Id == request.CountryId && country.IsActive, cancellationToken);

            if (!countryActive)
            {
                return ApplicationResult<CityResponse>.Failure(
                    new ApplicationError(ApplicationErrorType.Validation, "Country was not found or is inactive.", "countryId"));
            }

            city.CountryId = request.CountryId.Value;
        }

        if (request.Name is not null)
        {
            var name = request.Name.Trim();

            var nameTaken = await _context.Cities
                .AnyAsync(
                    other => other.Id != id
                        && other.CountryId == city.CountryId
                        && other.IsActive
                        && other.Name == name,
                    cancellationToken);

            if (nameTaken)
            {
                return ApplicationResult<CityResponse>.Failure(
                    new ApplicationError(ApplicationErrorType.Conflict, "A city with this name already exists in the selected country.", "name"));
            }

            city.Name = name;
        }

        city.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        var countryName = await _context.Countries
            .Where(country => country.Id == city.CountryId)
            .Select(country => country.Name)
            .FirstAsync(cancellationToken);

        return ApplicationResult<CityResponse>.Success(new CityResponse(
            city.Id,
            city.CountryId,
            countryName,
            city.Name,
            city.IsActive,
            city.CreatedAt,
            city.UpdatedAt));
    }
}

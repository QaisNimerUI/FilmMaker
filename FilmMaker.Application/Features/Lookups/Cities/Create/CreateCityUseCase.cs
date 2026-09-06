using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Cities.Common;
using FilmMaker.Application.Features.Lookups.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.Cities.Create;

public sealed record CreateCityRequest(long CountryId, string Name);

public sealed class CreateCityUseCase
{
    private readonly IFilmMakerDbContext _context;

    public CreateCityUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<CityResponse>> ExecuteAsync(
        CreateCityRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = LookupValidation.Name(request.Name, "City");
        if (validationError is not null)
        {
            return ApplicationResult<CityResponse>.Failure(validationError);
        }

        var name = request.Name.Trim();

        var country = await _context.Countries
            .AsNoTracking()
            .FirstOrDefaultAsync(
                country => country.Id == request.CountryId && country.IsActive,
                cancellationToken);

        if (country is null)
        {
            return ApplicationResult<CityResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Country was not found or is inactive.", "countryId"));
        }

        // Name comparison is case-insensitive at the database level (default SQL Server collation).
        var nameTaken = await _context.Cities
            .AnyAsync(
                city => city.CountryId == request.CountryId && city.IsActive && city.Name == name,
                cancellationToken);

        if (nameTaken)
        {
            return ApplicationResult<CityResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "A city with this name already exists in the selected country.", "name"));
        }

        var city = new City
        {
            CountryId = request.CountryId,
            Name = name,
            IsActive = true
        };

        _context.Cities.Add(city);
        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<CityResponse>.Success(new CityResponse(
            city.Id,
            city.CountryId,
            country.Name,
            city.Name,
            city.IsActive,
            city.CreatedAt,
            city.UpdatedAt));
    }
}

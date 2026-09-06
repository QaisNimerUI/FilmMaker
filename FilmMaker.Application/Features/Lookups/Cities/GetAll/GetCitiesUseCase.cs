using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Features.Lookups.Cities.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.Cities.GetAll;

public sealed class GetCitiesUseCase
{
    private readonly IFilmMakerDbContext _context;

    public GetCitiesUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CityResponse>> ExecuteAsync(
        long? countryId,
        CancellationToken cancellationToken)
    {
        var query = _context.Cities
            .AsNoTracking()
            .Where(city => city.IsActive);

        if (countryId is not null)
        {
            query = query.Where(city => city.CountryId == countryId);
        }

        return await query
            .OrderBy(city => city.Country.Name)
            .ThenBy(city => city.Name)
            .Select(city => new CityResponse(
                city.Id,
                city.CountryId,
                city.Country.Name,
                city.Name,
                city.IsActive,
                city.CreatedAt,
                city.UpdatedAt))
            .ToListAsync(cancellationToken);
    }
}

using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Features.Lookups.Cities.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.Cities.GetById;

public sealed class GetCityByIdUseCase
{
    private readonly IFilmMakerDbContext _context;

    public GetCityByIdUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<CityResponse?> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        return await _context.Cities
            .AsNoTracking()
            .Where(city => city.Id == id && city.IsActive)
            .Select(city => new CityResponse(
                city.Id,
                city.CountryId,
                city.Country.Name,
                city.Name,
                city.IsActive,
                city.CreatedAt,
                city.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken);
    }
}

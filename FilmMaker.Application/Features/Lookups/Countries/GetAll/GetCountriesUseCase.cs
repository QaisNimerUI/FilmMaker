using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Features.Lookups.Countries.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.Countries.GetAll;

public sealed class GetCountriesUseCase
{
    private readonly IFilmMakerDbContext _context;

    public GetCountriesUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CountryResponse>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        return await _context.Countries
            .AsNoTracking()
            .Where(country => country.IsActive)
            .OrderBy(country => country.Name)
            .Select(country => new CountryResponse(
                country.Id,
                country.Name,
                country.IsActive,
                country.CreatedAt,
                country.UpdatedAt))
            .ToListAsync(cancellationToken);
    }
}

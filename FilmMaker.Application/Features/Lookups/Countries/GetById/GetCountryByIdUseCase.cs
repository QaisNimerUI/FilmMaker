using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Features.Lookups.Countries.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.Countries.GetById;

public sealed class GetCountryByIdUseCase
{
    private readonly IFilmMakerDbContext _context;

    public GetCountryByIdUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<CountryResponse?> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        return await _context.Countries
            .AsNoTracking()
            .Where(country => country.Id == id && country.IsActive)
            .Select(country => new CountryResponse(
                country.Id,
                country.Name,
                country.IsActive,
                country.CreatedAt,
                country.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken);
    }
}

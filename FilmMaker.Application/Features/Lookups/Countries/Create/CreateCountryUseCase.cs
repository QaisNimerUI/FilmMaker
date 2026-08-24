using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Countries.Common;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.Lookups.Countries.Create;

public sealed record CreateCountryRequest(string Name);

public sealed class CreateCountryUseCase
{
    private readonly IFilmMakerDbContext _context;

    public CreateCountryUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<CountryResponse>> ExecuteAsync(
        CreateCountryRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = CountryValidation.Name(request.Name);
        if (validationError is not null)
        {
            return ApplicationResult<CountryResponse>.Failure(validationError);
        }

        var country = new Country
        {
            Name = request.Name.Trim(),
            IsActive = true
        };

        _context.Countries.Add(country);
        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<CountryResponse>.Success(new CountryResponse(
            country.Id,
            country.Name,
            country.IsActive,
            country.CreatedAt,
            country.UpdatedAt));
    }
}

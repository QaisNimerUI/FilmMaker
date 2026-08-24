using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Countries.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.Countries.Update;

public sealed record UpdateCountryRequest(string Name);

public sealed class UpdateCountryUseCase
{
    private readonly IFilmMakerDbContext _context;

    public UpdateCountryUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<CountryResponse>> ExecuteAsync(
        long id,
        UpdateCountryRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = CountryValidation.Name(request.Name);
        if (validationError is not null)
        {
            return ApplicationResult<CountryResponse>.Failure(validationError);
        }

        var country = await _context.Countries
            .FirstOrDefaultAsync(country => country.Id == id && country.IsActive, cancellationToken);

        if (country is null)
        {
            return ApplicationResult<CountryResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Country was not found."));
        }

        country.Name = request.Name.Trim();
        country.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<CountryResponse>.Success(new CountryResponse(
            country.Id,
            country.Name,
            country.IsActive,
            country.CreatedAt,
            country.UpdatedAt));
    }
}

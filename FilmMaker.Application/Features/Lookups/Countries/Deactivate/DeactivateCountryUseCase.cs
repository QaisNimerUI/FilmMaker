using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.Countries.Deactivate;

public sealed class DeactivateCountryUseCase
{
    private readonly IFilmMakerDbContext _context;

    public DeactivateCountryUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<bool>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var country = await _context.Countries
            .FirstOrDefaultAsync(country => country.Id == id && country.IsActive, cancellationToken);

        if (country is null)
        {
            return ApplicationResult<bool>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Country was not found."));
        }

        country.IsActive = false;
        country.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<bool>.Success(true);
    }
}

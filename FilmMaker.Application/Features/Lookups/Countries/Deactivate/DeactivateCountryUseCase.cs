using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.Countries.Deactivate;

public sealed class DeactivateCountryUseCase
{
    private readonly IFilmMakerDbContext _context;

    public DeactivateCountryUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<LookupDeactivatedResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var country = await _context.Countries
            .FirstOrDefaultAsync(country => country.Id == id && country.IsActive, cancellationToken);

        if (country is null)
        {
            return ApplicationResult<LookupDeactivatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Country was not found or is already inactive."));
        }

        var isInUse = await _context.Cities.AnyAsync(city => city.CountryId == id && city.IsActive, cancellationToken)
            || await _context.ProductionCompanyProfiles.AnyAsync(company => company.CountryId == id && company.IsActive, cancellationToken);

        if (isInUse)
        {
            return ApplicationResult<LookupDeactivatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This country is in use and cannot be deactivated."));
        }

        country.IsActive = false;
        country.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<LookupDeactivatedResponse>.Success(
            new LookupDeactivatedResponse("Country deactivated successfully.", country.Id, country.IsActive));
    }
}

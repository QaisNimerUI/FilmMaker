using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.Cities.Deactivate;

public sealed class DeactivateCityUseCase
{
    private readonly IFilmMakerDbContext _context;

    public DeactivateCityUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<LookupDeactivatedResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var city = await _context.Cities
            .FirstOrDefaultAsync(city => city.Id == id && city.IsActive, cancellationToken);

        if (city is null)
        {
            return ApplicationResult<LookupDeactivatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "City was not found or is already inactive."));
        }

        var isInUse = await _context.Locations.AnyAsync(location => location.CityId == id && location.IsActive, cancellationToken)
            || await _context.LocationManagerCities.AnyAsync(managerCity => managerCity.CityId == id && managerCity.IsActive, cancellationToken)
            || await _context.ProductionCompanyProfiles.AnyAsync(company => company.CityId == id && company.IsActive, cancellationToken)
            || await _context.ServiceProviderCities.AnyAsync(providerCity => providerCity.CityId == id && providerCity.IsActive, cancellationToken);

        if (isInUse)
        {
            return ApplicationResult<LookupDeactivatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This city is in use and cannot be deactivated."));
        }

        city.IsActive = false;
        city.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<LookupDeactivatedResponse>.Success(
            new LookupDeactivatedResponse("City deactivated successfully.", city.Id, city.IsActive));
    }
}

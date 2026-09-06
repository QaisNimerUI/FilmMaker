using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Drivers.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Drivers.GetList;

/// <summary>Every active driver on an itinerary the current manager owns.</summary>
public sealed class GetDriversUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetDriversUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<DriverResponse>>> ExecuteAsync(
        long itineraryId,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<DriverResponse>>.Failure(managerResult.Errors.ToArray());
        }

        var itineraryResult = await OwnedItinerary.LoadTrackedAsync(
            _context, itineraryId, managerResult.Value!.Id, cancellationToken);

        if (!itineraryResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<DriverResponse>>.Failure(itineraryResult.Errors.ToArray());
        }

        var drivers = await _context.ItineraryDrivers
            .AsNoTracking()
            .Where(driver => driver.ItineraryId == itineraryId && driver.IsActive)
            .OrderBy(driver => driver.Id)
            .Select(DriverProjections.ToResponse)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<DriverResponse>>.Success(drivers);
    }
}

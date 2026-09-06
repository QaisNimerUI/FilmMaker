using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Vehicles.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Vehicles.GetList;

/// <summary>Every active vehicle on an itinerary the current manager owns.</summary>
public sealed class GetVehiclesUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetVehiclesUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<VehicleResponse>>> ExecuteAsync(
        long itineraryId,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<VehicleResponse>>.Failure(managerResult.Errors.ToArray());
        }

        var itineraryResult = await OwnedItinerary.LoadTrackedAsync(
            _context, itineraryId, managerResult.Value!.Id, cancellationToken);

        if (!itineraryResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<VehicleResponse>>.Failure(itineraryResult.Errors.ToArray());
        }

        var vehicles = await _context.ItineraryVehicles
            .AsNoTracking()
            .Where(vehicle => vehicle.ItineraryId == itineraryId && vehicle.IsActive)
            .OrderBy(vehicle => vehicle.Id)
            .Select(VehicleProjections.ToResponse)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<VehicleResponse>>.Success(vehicles);
    }
}

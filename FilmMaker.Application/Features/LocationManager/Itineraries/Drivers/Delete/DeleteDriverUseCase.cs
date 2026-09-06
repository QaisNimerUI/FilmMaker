using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Drivers.Delete;

/// <summary>
/// Soft delete of one driver. Any vehicle that pointed at this driver keeps its record but its
/// <c>DriverId</c> is cleared, so the vehicle is never orphaned against a deleted driver.
/// </summary>
public sealed class DeleteDriverUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteDriverUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ItineraryStateResponse>> ExecuteAsync(
        long itineraryId,
        long driverId,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<ItineraryStateResponse>.Failure(managerResult.Errors.ToArray());
        }

        var itineraryResult = await OwnedItinerary.LoadTrackedAsync(
            _context, itineraryId, managerResult.Value!.Id, cancellationToken);

        if (!itineraryResult.IsSuccess)
        {
            return ApplicationResult<ItineraryStateResponse>.Failure(itineraryResult.Errors.ToArray());
        }

        var driver = await _context.ItineraryDrivers
            .FirstOrDefaultAsync(
                driver => driver.Id == driverId && driver.ItineraryId == itineraryId,
                cancellationToken);

        if (driver is null)
        {
            return ApplicationResult<ItineraryStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Driver was not found."));
        }

        if (!driver.IsActive)
        {
            return ApplicationResult<ItineraryStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Driver is already deleted."));
        }

        var assignedVehicles = await _context.ItineraryVehicles
            .Where(vehicle => vehicle.ItineraryId == itineraryId && vehicle.DriverId == driverId)
            .ToListAsync(cancellationToken);

        var currentUserId = _currentUserService.UserId;

        foreach (var vehicle in assignedVehicles)
        {
            vehicle.DriverId = null;
            vehicle.UpdatedAt = DateTime.UtcNow;
            vehicle.UpdatedBy = currentUserId;
        }

        driver.IsActive = false;
        driver.UpdatedAt = DateTime.UtcNow;
        driver.UpdatedBy = currentUserId;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ItineraryStateResponse>.Success(
            new ItineraryStateResponse("Driver deleted successfully.", driver.Id, driver.IsActive));
    }
}

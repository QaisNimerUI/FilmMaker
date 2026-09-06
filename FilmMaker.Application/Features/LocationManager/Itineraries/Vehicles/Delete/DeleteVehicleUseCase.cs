using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Vehicles.Delete;

/// <summary>Soft delete of one vehicle.</summary>
public sealed class DeleteVehicleUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteVehicleUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ItineraryStateResponse>> ExecuteAsync(
        long itineraryId,
        long vehicleId,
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

        var vehicle = await _context.ItineraryVehicles
            .FirstOrDefaultAsync(
                vehicle => vehicle.Id == vehicleId && vehicle.ItineraryId == itineraryId,
                cancellationToken);

        if (vehicle is null)
        {
            return ApplicationResult<ItineraryStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Vehicle was not found."));
        }

        if (!vehicle.IsActive)
        {
            return ApplicationResult<ItineraryStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Vehicle is already deleted."));
        }

        vehicle.IsActive = false;
        vehicle.UpdatedAt = DateTime.UtcNow;
        vehicle.UpdatedBy = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ItineraryStateResponse>.Success(
            new ItineraryStateResponse("Vehicle deleted successfully.", vehicle.Id, vehicle.IsActive));
    }
}

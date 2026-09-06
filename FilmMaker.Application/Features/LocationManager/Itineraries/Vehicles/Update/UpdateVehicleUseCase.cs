using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Vehicles.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Vehicles.Update;

/// <summary>
/// Partial update: only fields present in the request change. To detach the driver, send
/// <c>driverId</c> as <c>0</c>; any other value must be a driver on the same itinerary.
/// </summary>
public sealed record UpdateVehicleRequest(
    string? VehicleType,
    string? PlateNumber,
    int? Capacity,
    long? DriverId,
    string? Notes);

public sealed class UpdateVehicleUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateVehicleUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<VehicleResponse>> ExecuteAsync(
        long itineraryId,
        long vehicleId,
        UpdateVehicleRequest request,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<VehicleResponse>.Failure(managerResult.Errors.ToArray());
        }

        var itineraryResult = await OwnedItinerary.LoadActiveTrackedAsync(
            _context, itineraryId, managerResult.Value!.Id, cancellationToken);

        if (!itineraryResult.IsSuccess)
        {
            return ApplicationResult<VehicleResponse>.Failure(itineraryResult.Errors.ToArray());
        }

        var vehicle = await _context.ItineraryVehicles
            .FirstOrDefaultAsync(
                vehicle => vehicle.Id == vehicleId && vehicle.ItineraryId == itineraryId && vehicle.IsActive,
                cancellationToken);

        if (vehicle is null)
        {
            return ApplicationResult<VehicleResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Vehicle was not found."));
        }

        if (request.VehicleType is not null)
        {
            var typeError = ItineraryValidation.RequiredText(request.VehicleType, "vehicleType", 100);
            if (typeError is not null)
            {
                return ApplicationResult<VehicleResponse>.Failure(typeError);
            }

            vehicle.VehicleType = request.VehicleType.Trim();
        }

        if (request.PlateNumber is not null)
        {
            var plateError = ItineraryValidation.RequiredText(request.PlateNumber, "plateNumber", 50);
            if (plateError is not null)
            {
                return ApplicationResult<VehicleResponse>.Failure(plateError);
            }

            vehicle.PlateNumber = request.PlateNumber.Trim();
        }

        if (request.Capacity is not null)
        {
            if (request.Capacity < 1)
            {
                return ApplicationResult<VehicleResponse>.Failure(
                    new ApplicationError(ApplicationErrorType.Validation, "Capacity must be at least 1.", "capacity"));
            }

            vehicle.Capacity = request.Capacity;
        }

        if (request.DriverId is not null)
        {
            if (request.DriverId == 0)
            {
                vehicle.DriverId = null;
            }
            else
            {
                var driverOnItinerary = await _context.ItineraryDrivers.AnyAsync(
                    driver => driver.Id == request.DriverId
                        && driver.ItineraryId == itineraryId
                        && driver.IsActive,
                    cancellationToken);

                if (!driverOnItinerary)
                {
                    return ApplicationResult<VehicleResponse>.Failure(
                        new ApplicationError(ApplicationErrorType.Validation, "Driver was not found on this itinerary.", "driverId"));
                }

                vehicle.DriverId = request.DriverId;
            }
        }

        if (request.Notes is not null)
        {
            vehicle.Notes = ItineraryValidation.NormalizeOptionalText(request.Notes);
        }

        vehicle.UpdatedAt = DateTime.UtcNow;
        vehicle.UpdatedBy = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.ItineraryVehicles
            .AsNoTracking()
            .Where(saved => saved.Id == vehicle.Id)
            .Select(VehicleProjections.ToResponse)
            .FirstAsync(cancellationToken);

        return ApplicationResult<VehicleResponse>.Success(response);
    }
}

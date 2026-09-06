using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Vehicles.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Vehicles.Add;

public sealed record AddVehicleRequest(
    string VehicleType,
    string PlateNumber,
    int? Capacity,
    long? DriverId,
    string? Notes);

/// <summary>
/// Adds a vehicle to an itinerary the current manager owns. An optional <c>driverId</c> must be a
/// driver on the same itinerary.
/// </summary>
public sealed class AddVehicleUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public AddVehicleUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<VehicleResponse>> ExecuteAsync(
        long itineraryId,
        AddVehicleRequest request,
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

        var validationError = ItineraryValidation.RequiredText(request.VehicleType, "vehicleType", 100)
            ?? ItineraryValidation.RequiredText(request.PlateNumber, "plateNumber", 50)
            ?? Capacity(request.Capacity);

        if (validationError is not null)
        {
            return ApplicationResult<VehicleResponse>.Failure(validationError);
        }

        if (request.DriverId is not null)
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
        }

        var currentUserId = _currentUserService.UserId;

        var vehicle = new ItineraryVehicle
        {
            ItineraryId = itineraryId,
            VehicleType = request.VehicleType.Trim(),
            PlateNumber = request.PlateNumber.Trim(),
            Capacity = request.Capacity,
            DriverId = request.DriverId,
            Notes = ItineraryValidation.NormalizeOptionalText(request.Notes),
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.ItineraryVehicles.Add(vehicle);
        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.ItineraryVehicles
            .AsNoTracking()
            .Where(saved => saved.Id == vehicle.Id)
            .Select(VehicleProjections.ToResponse)
            .FirstAsync(cancellationToken);

        return ApplicationResult<VehicleResponse>.Success(response);
    }

    private static ApplicationError? Capacity(int? capacity)
    {
        if (capacity is not null && capacity < 1)
        {
            return new ApplicationError(ApplicationErrorType.Validation, "Capacity must be at least 1.", "capacity");
        }

        return null;
    }
}

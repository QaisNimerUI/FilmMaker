using FilmMaker.Application.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Common;

/// <summary>
/// Builds the read-time <see cref="ItinerarySummary"/> for an itinerary: head-counts, total seats,
/// and a list of plain-language warnings for logical mismatches. Nothing here blocks a write - it
/// only surfaces problems the manager should notice (too few seats, stops without coordinates,
/// drivers with no vehicle, an empty itinerary).
/// </summary>
internal static class ItinerarySummaryLoader
{
    private sealed record VehicleCapacityInfo(int? Capacity, long? DriverId);

    public static async Task<ItinerarySummary> LoadAsync(
        IFilmMakerDbContext context,
        long itineraryId,
        int stopCount,
        int stopsMissingCoordinates,
        CancellationToken cancellationToken)
    {
        var crewCount = await context.ItineraryCrewMembers
            .CountAsync(crewMember => crewMember.ItineraryId == itineraryId && crewMember.IsActive, cancellationToken);

        var driverIds = await context.ItineraryDrivers
            .Where(driver => driver.ItineraryId == itineraryId && driver.IsActive)
            .Select(driver => driver.Id)
            .ToListAsync(cancellationToken);

        var vehicles = await context.ItineraryVehicles
            .Where(vehicle => vehicle.ItineraryId == itineraryId && vehicle.IsActive)
            .Select(vehicle => new VehicleCapacityInfo(vehicle.Capacity, vehicle.DriverId))
            .ToListAsync(cancellationToken);

        var driverCount = driverIds.Count;
        var peopleCount = crewCount + driverCount;
        var totalCapacity = vehicles.Sum(vehicle => vehicle.Capacity ?? 0);
        var hasEnoughCapacity = peopleCount <= totalCapacity;

        var warnings = new List<string>();

        if (peopleCount > 0 && peopleCount > totalCapacity)
        {
            warnings.Add(
                $"{peopleCount} people planned (crew + drivers) but total vehicle capacity is only {totalCapacity}.");
        }

        var vehiclesWithoutCapacity = vehicles.Count(vehicle => vehicle.Capacity is null);
        if (vehiclesWithoutCapacity > 0)
        {
            warnings.Add($"{vehiclesWithoutCapacity} vehicle(s) have no seat count set.");
        }

        var driversWithVehicle = vehicles
            .Where(vehicle => vehicle.DriverId is not null)
            .Select(vehicle => vehicle.DriverId!.Value)
            .ToHashSet();

        var unassignedDrivers = driverIds.Count(driverId => !driversWithVehicle.Contains(driverId));
        if (unassignedDrivers > 0)
        {
            warnings.Add($"{unassignedDrivers} driver(s) are not assigned to any vehicle.");
        }

        if (stopsMissingCoordinates > 0)
        {
            warnings.Add($"{stopsMissingCoordinates} stop(s) have no coordinates and will not appear on the map.");
        }

        if (stopCount == 0)
        {
            warnings.Add("No stops have been added yet.");
        }

        return new ItinerarySummary(
            peopleCount,
            crewCount,
            driverCount,
            vehicles.Count,
            totalCapacity,
            hasEnoughCapacity,
            warnings);
    }
}

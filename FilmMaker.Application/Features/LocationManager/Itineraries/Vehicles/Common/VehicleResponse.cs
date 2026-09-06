using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Vehicles.Common;

public sealed record VehicleResponse(
    long Id,
    long ItineraryId,
    string VehicleType,
    string PlateNumber,
    int? Capacity,
    long? DriverId,
    string? DriverName,
    string? Notes,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

internal static class VehicleProjections
{
    public static readonly Expression<Func<ItineraryVehicle, VehicleResponse>> ToResponse =
        vehicle => new VehicleResponse(
            vehicle.Id,
            vehicle.ItineraryId,
            vehicle.VehicleType,
            vehicle.PlateNumber,
            vehicle.Capacity,
            vehicle.DriverId,
            vehicle.Driver == null ? null : vehicle.Driver.FullName,
            vehicle.Notes,
            vehicle.CreatedAt,
            vehicle.UpdatedAt);
}

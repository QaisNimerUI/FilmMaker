using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Drivers.Common;

public sealed record DriverResponse(
    long Id,
    long ItineraryId,
    string FullName,
    string? PhoneNumber,
    string? LicenseNumber,
    string? Notes,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

internal static class DriverProjections
{
    public static readonly Expression<Func<ItineraryDriver, DriverResponse>> ToResponse =
        driver => new DriverResponse(
            driver.Id,
            driver.ItineraryId,
            driver.FullName,
            driver.PhoneNumber,
            driver.LicenseNumber,
            driver.Notes,
            driver.CreatedAt,
            driver.UpdatedAt);
}

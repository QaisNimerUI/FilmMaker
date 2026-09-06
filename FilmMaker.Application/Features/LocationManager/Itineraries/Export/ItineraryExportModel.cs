using FilmMaker.Application.Features.LocationManager.Itineraries.Common;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Export;

/// <summary>
/// Everything a rendered itinerary document shows, gathered by <see cref="ExportItineraryUseCase"/>
/// and handed to an <c>IItineraryPdfGenerator</c>. It is a plain data shape - no rendering concerns.
/// </summary>
public sealed record ItineraryExportModel(
    long Id,
    string Title,
    string? ProjectName,
    DateOnly? StartDate,
    DateOnly? EndDate,
    DateTime GeneratedAtUtc,
    ItinerarySummary Summary,
    IReadOnlyList<ItineraryExportStop> Stops,
    IReadOnlyList<ItineraryExportCrewMember> CrewMembers,
    IReadOnlyList<ItineraryExportDriver> Drivers,
    IReadOnlyList<ItineraryExportVehicle> Vehicles);

public sealed record ItineraryExportStop(
    int StopOrder,
    string? Name,
    decimal? Latitude,
    decimal? Longitude,
    DateOnly? VisitDate,
    TimeOnly? ArrivalTime,
    TimeOnly? DepartureTime,
    string? Notes);

public sealed record ItineraryExportCrewMember(
    string FullName,
    string JobTitleName,
    string? PhoneNumber,
    string? Notes);

public sealed record ItineraryExportDriver(
    string FullName,
    string? PhoneNumber,
    string? LicenseNumber,
    string? Notes);

public sealed record ItineraryExportVehicle(
    string VehicleType,
    string PlateNumber,
    int? Capacity,
    string? DriverName,
    string? Notes);

/// <summary>The generated document: raw bytes plus a suggested download file name.</summary>
public sealed record ItineraryExportFile(byte[] Content, string FileName);

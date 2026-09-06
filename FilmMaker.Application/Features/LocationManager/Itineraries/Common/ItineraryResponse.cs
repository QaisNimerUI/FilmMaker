namespace FilmMaker.Application.Features.LocationManager.Itineraries.Common;

/// <summary>Row shape for the "my itineraries" list.</summary>
public sealed record ItinerarySummaryResponse(
    long Id,
    long? ProjectId,
    string? ProjectName,
    string Title,
    DateOnly? StartDate,
    DateOnly? EndDate,
    int StopCount,
    DateTime CreatedAt);

/// <summary>A single stop inside an itinerary.</summary>
public sealed record ItineraryStopResponse(
    long Id,
    int StopOrder,
    long? LocationId,
    string? StopName,
    decimal? Latitude,
    decimal? Longitude,
    DateOnly? VisitDate,
    TimeOnly? ArrivalTime,
    TimeOnly? DepartureTime,
    string? Notes);

/// <summary>Full itinerary detail, stops included and ordered by <see cref="ItineraryStopResponse.StopOrder"/>.</summary>
public sealed record ItineraryResponse(
    long Id,
    long? ProjectId,
    string? ProjectName,
    string Title,
    DateOnly? StartDate,
    DateOnly? EndDate,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<ItineraryStopResponse> Stops)
{
    /// <summary>
    /// Read-time roll-up: head-counts, total seats, and any logical mismatches (too few seats,
    /// stops without coordinates, drivers with no vehicle). Purely informational - nothing is
    /// blocked. Only the single-itinerary detail endpoint fills this in; it is <c>null</c> on the
    /// create / update responses.
    /// </summary>
    public ItinerarySummary? Summary { get; init; }
}

/// <summary>The <see cref="ItineraryResponse.Summary"/> payload. See that property for intent.</summary>
public sealed record ItinerarySummary(
    int PeopleCount,
    int CrewCount,
    int DriverCount,
    int VehicleCount,
    int TotalVehicleCapacity,
    bool HasEnoughCapacity,
    IReadOnlyList<string> Warnings);

/// <summary>Returned by the soft-delete endpoints for an itinerary or one of its stops.</summary>
public sealed record ItineraryStateResponse(string Message, long Id, bool IsActive);

/// <summary>One plottable point for the map view (only stops that carry coordinates are included).</summary>
public sealed record ItineraryMapStop(
    int StopOrder,
    string? Name,
    decimal Latitude,
    decimal Longitude,
    DateOnly? VisitDate);

/// <summary>
/// The bounding box around every plotted stop so the client map can fit its view without extra
/// maths. <c>null</c> when no stop has coordinates.
/// </summary>
public sealed record ItineraryMapBounds(
    decimal MinLatitude,
    decimal MinLongitude,
    decimal MaxLatitude,
    decimal MaxLongitude);

/// <summary>Data the client needs to draw the itinerary on a map. The server does not render a map.</summary>
public sealed record ItineraryMapResponse(
    long ItineraryId,
    string Title,
    IReadOnlyList<ItineraryMapStop> Stops,
    ItineraryMapBounds? Bounds);

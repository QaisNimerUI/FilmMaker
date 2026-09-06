using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Common;

/// <summary>
/// Single source of truth for the read shape of an itinerary. Only active stops are projected, and
/// they are ordered by <see cref="ItineraryStop.StopOrder"/>.
/// </summary>
internal static class ItineraryProjections
{
    public static readonly Expression<Func<Itinerary, ItinerarySummaryResponse>> ToSummary =
        itinerary => new ItinerarySummaryResponse(
            itinerary.Id,
            itinerary.ProjectId,
            itinerary.Project == null ? null : itinerary.Project.ProjectName,
            itinerary.Title,
            itinerary.StartDate,
            itinerary.EndDate,
            itinerary.ItineraryStops.Count(stop => stop.IsActive),
            itinerary.CreatedAt);

    public static readonly Expression<Func<Itinerary, ItineraryResponse>> ToDetail =
        itinerary => new ItineraryResponse(
            itinerary.Id,
            itinerary.ProjectId,
            itinerary.Project == null ? null : itinerary.Project.ProjectName,
            itinerary.Title,
            itinerary.StartDate,
            itinerary.EndDate,
            itinerary.IsActive,
            itinerary.CreatedAt,
            itinerary.UpdatedAt,
            itinerary.ItineraryStops
                .Where(stop => stop.IsActive)
                .OrderBy(stop => stop.StopOrder)
                .Select(stop => new ItineraryStopResponse(
                    stop.Id,
                    stop.StopOrder,
                    stop.LocationId,
                    stop.ExternalLocationName ?? (stop.Location == null ? null : stop.Location.Name),
                    stop.Latitude ?? (stop.Location == null ? null : stop.Location.Latitude),
                    stop.Longitude ?? (stop.Location == null ? null : stop.Location.Longitude),
                    stop.VisitDate,
                    stop.ArrivalTime,
                    stop.DepartureTime,
                    stop.Notes))
                .ToList());

    public static readonly Expression<Func<ItineraryStop, ItineraryStopResponse>> StopToResponse =
        stop => new ItineraryStopResponse(
            stop.Id,
            stop.StopOrder,
            stop.LocationId,
            stop.ExternalLocationName ?? (stop.Location == null ? null : stop.Location.Name),
            stop.Latitude ?? (stop.Location == null ? null : stop.Location.Latitude),
            stop.Longitude ?? (stop.Location == null ? null : stop.Location.Longitude),
            stop.VisitDate,
            stop.ArrivalTime,
            stop.DepartureTime,
            stop.Notes);
}

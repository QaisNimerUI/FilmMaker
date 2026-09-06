using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Map;

/// <summary>
/// The data a client needs to draw the itinerary on a map: every active stop that has coordinates,
/// ordered by <c>StopOrder</c>, plus a bounding box so the map can fit its view. A stop's own
/// coordinates win; when it points at an internal location and has none of its own, the location's
/// coordinates are used. The server renders nothing.
/// </summary>
public sealed class GetItineraryMapUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetItineraryMapUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ItineraryMapResponse>> ExecuteAsync(
        long itineraryId,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<ItineraryMapResponse>.Failure(managerResult.Errors.ToArray());
        }

        var itinerary = await _context.Itineraries
            .AsNoTracking()
            .Where(itinerary => itinerary.Id == itineraryId
                && itinerary.LocationManagerId == managerResult.Value!.Id
                && itinerary.IsActive)
            .Select(itinerary => new { itinerary.Id, itinerary.Title })
            .FirstOrDefaultAsync(cancellationToken);

        if (itinerary is null)
        {
            return ApplicationResult<ItineraryMapResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Itinerary was not found."));
        }

        var points = await _context.ItineraryStops
            .AsNoTracking()
            .Where(stop => stop.ItineraryId == itineraryId && stop.IsActive)
            .OrderBy(stop => stop.StopOrder)
            .Select(stop => new
            {
                stop.StopOrder,
                Name = stop.ExternalLocationName ?? (stop.Location == null ? null : stop.Location.Name),
                Latitude = stop.Latitude ?? (stop.Location == null ? null : stop.Location.Latitude),
                Longitude = stop.Longitude ?? (stop.Location == null ? null : stop.Location.Longitude),
                stop.VisitDate
            })
            .ToListAsync(cancellationToken);

        var plotted = points
            .Where(point => point.Latitude is not null && point.Longitude is not null)
            .Select(point => new ItineraryMapStop(
                point.StopOrder,
                point.Name,
                point.Latitude!.Value,
                point.Longitude!.Value,
                point.VisitDate))
            .ToList();

        ItineraryMapBounds? bounds = plotted.Count == 0
            ? null
            : new ItineraryMapBounds(
                plotted.Min(point => point.Latitude),
                plotted.Min(point => point.Longitude),
                plotted.Max(point => point.Latitude),
                plotted.Max(point => point.Longitude));

        return ApplicationResult<ItineraryMapResponse>.Success(
            new ItineraryMapResponse(itinerary.Id, itinerary.Title, plotted, bounds));
    }
}

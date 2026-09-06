using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.GetById;

/// <summary>Full detail (stops included) of one active itinerary owned by the current manager.</summary>
public sealed class GetMyItineraryByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyItineraryByIdUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ItineraryResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<ItineraryResponse>.Failure(managerResult.Errors.ToArray());
        }

        var itinerary = await _context.Itineraries
            .AsNoTracking()
            .Where(itinerary => itinerary.Id == id
                && itinerary.LocationManagerId == managerResult.Value!.Id
                && itinerary.IsActive)
            .Select(ItineraryProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        if (itinerary is null)
        {
            return ApplicationResult<ItineraryResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Itinerary was not found."));
        }

        var stopsMissingCoordinates = itinerary.Stops.Count(stop => stop.Latitude is null || stop.Longitude is null);

        var summary = await ItinerarySummaryLoader.LoadAsync(
            _context, id, itinerary.Stops.Count, stopsMissingCoordinates, cancellationToken);

        return ApplicationResult<ItineraryResponse>.Success(itinerary with { Summary = summary });
    }
}

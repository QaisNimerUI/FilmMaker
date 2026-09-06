using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Stops.Update;

/// <summary>
/// Partial update of a stop's schedule and notes. The stop's target (internal location vs external
/// name) is fixed once created - delete the stop and add a new one to change it.
/// </summary>
public sealed record UpdateItineraryStopRequest(
    decimal? Latitude,
    decimal? Longitude,
    DateOnly? VisitDate,
    TimeOnly? ArrivalTime,
    TimeOnly? DepartureTime,
    int? StopOrder,
    string? Notes);

public sealed class UpdateItineraryStopUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateItineraryStopUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ItineraryStopResponse>> ExecuteAsync(
        long itineraryId,
        long stopId,
        UpdateItineraryStopRequest request,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<ItineraryStopResponse>.Failure(managerResult.Errors.ToArray());
        }

        var itineraryResult = await OwnedItinerary.LoadTrackedAsync(
            _context, itineraryId, managerResult.Value!.Id, cancellationToken);

        if (!itineraryResult.IsSuccess)
        {
            return ApplicationResult<ItineraryStopResponse>.Failure(itineraryResult.Errors.ToArray());
        }

        if (!itineraryResult.Value!.IsActive)
        {
            return ApplicationResult<ItineraryStopResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "A deleted itinerary cannot be modified."));
        }

        var stop = await _context.ItineraryStops
            .FirstOrDefaultAsync(
                stop => stop.Id == stopId && stop.ItineraryId == itineraryId && stop.IsActive,
                cancellationToken);

        if (stop is null)
        {
            return ApplicationResult<ItineraryStopResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Itinerary stop was not found."));
        }

        var timeError = ItineraryValidation.TimeRange(
            request.ArrivalTime ?? stop.ArrivalTime,
            request.DepartureTime ?? stop.DepartureTime);

        if (timeError is not null)
        {
            return ApplicationResult<ItineraryStopResponse>.Failure(timeError);
        }

        if (request.Latitude is not null)
        {
            stop.Latitude = request.Latitude;
        }

        if (request.Longitude is not null)
        {
            stop.Longitude = request.Longitude;
        }

        if (request.VisitDate is not null)
        {
            stop.VisitDate = request.VisitDate;
        }

        if (request.ArrivalTime is not null)
        {
            stop.ArrivalTime = request.ArrivalTime;
        }

        if (request.DepartureTime is not null)
        {
            stop.DepartureTime = request.DepartureTime;
        }

        if (request.StopOrder is not null)
        {
            stop.StopOrder = request.StopOrder.Value;
        }

        if (request.Notes is not null)
        {
            stop.Notes = ItineraryValidation.NormalizeOptionalText(request.Notes);
        }

        stop.UpdatedAt = DateTime.UtcNow;
        stop.UpdatedBy = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.ItineraryStops
            .AsNoTracking()
            .Where(saved => saved.Id == stop.Id)
            .Select(ItineraryProjections.StopToResponse)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ItineraryStopResponse>.Success(response);
    }
}

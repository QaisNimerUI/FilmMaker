using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Stops.Add;

public sealed record AddItineraryStopRequest(
    long? LocationId,
    string? ExternalLocationName,
    decimal? Latitude,
    decimal? Longitude,
    DateOnly? VisitDate,
    TimeOnly? ArrivalTime,
    TimeOnly? DepartureTime,
    int? StopOrder,
    string? Notes);

/// <summary>
/// Adds a stop to an itinerary the current manager owns. A stop points at either an internal
/// location (<c>locationId</c>) or a free-text external place (<c>externalLocationName</c>), never
/// both. When <c>stopOrder</c> is omitted the stop is appended to the end.
/// </summary>
public sealed class AddItineraryStopUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public AddItineraryStopUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ItineraryStopResponse>> ExecuteAsync(
        long itineraryId,
        AddItineraryStopRequest request,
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

        var validationError = ItineraryValidation.StopTarget(request.LocationId, request.ExternalLocationName)
            ?? ItineraryValidation.TimeRange(request.ArrivalTime, request.DepartureTime);

        if (validationError is not null)
        {
            return ApplicationResult<ItineraryStopResponse>.Failure(validationError);
        }

        decimal? locationLatitude = null;
        decimal? locationLongitude = null;

        if (request.LocationId is not null)
        {
            var location = await _context.Locations
                .AsNoTracking()
                .Where(location => location.Id == request.LocationId && location.IsActive)
                .Select(location => new { location.Latitude, location.Longitude })
                .FirstOrDefaultAsync(cancellationToken);

            if (location is null)
            {
                return ApplicationResult<ItineraryStopResponse>.Failure(
                    new ApplicationError(ApplicationErrorType.Validation, "Location was not found or is inactive.", "locationId"));
            }

            locationLatitude = location.Latitude;
            locationLongitude = location.Longitude;
        }

        var stopOrder = request.StopOrder ?? await NextStopOrderAsync(itineraryId, cancellationToken);
        var currentUserId = _currentUserService.UserId;

        var stop = new ItineraryStop
        {
            ItineraryId = itineraryId,
            LocationId = request.LocationId,
            ExternalLocationName = request.LocationId is null
                ? ItineraryValidation.NormalizeOptionalText(request.ExternalLocationName)
                : null,
            Latitude = request.Latitude ?? locationLatitude,
            Longitude = request.Longitude ?? locationLongitude,
            VisitDate = request.VisitDate,
            ArrivalTime = request.ArrivalTime,
            DepartureTime = request.DepartureTime,
            StopOrder = stopOrder,
            Notes = ItineraryValidation.NormalizeOptionalText(request.Notes),
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.ItineraryStops.Add(stop);
        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.ItineraryStops
            .AsNoTracking()
            .Where(saved => saved.Id == stop.Id)
            .Select(ItineraryProjections.StopToResponse)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ItineraryStopResponse>.Success(response);
    }

    private async Task<int> NextStopOrderAsync(long itineraryId, CancellationToken cancellationToken)
    {
        var highest = await _context.ItineraryStops
            .Where(stop => stop.ItineraryId == itineraryId && stop.IsActive)
            .Select(stop => (int?)stop.StopOrder)
            .MaxAsync(cancellationToken);

        return (highest ?? 0) + 1;
    }
}

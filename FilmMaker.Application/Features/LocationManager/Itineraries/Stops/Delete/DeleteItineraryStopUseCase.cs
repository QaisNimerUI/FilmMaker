using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Stops.Delete;

/// <summary>Soft delete of a single stop; other stops keep their order untouched.</summary>
public sealed class DeleteItineraryStopUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteItineraryStopUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ItineraryStateResponse>> ExecuteAsync(
        long itineraryId,
        long stopId,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<ItineraryStateResponse>.Failure(managerResult.Errors.ToArray());
        }

        var itineraryResult = await OwnedItinerary.LoadTrackedAsync(
            _context, itineraryId, managerResult.Value!.Id, cancellationToken);

        if (!itineraryResult.IsSuccess)
        {
            return ApplicationResult<ItineraryStateResponse>.Failure(itineraryResult.Errors.ToArray());
        }

        var stop = await _context.ItineraryStops
            .FirstOrDefaultAsync(
                stop => stop.Id == stopId && stop.ItineraryId == itineraryId,
                cancellationToken);

        if (stop is null)
        {
            return ApplicationResult<ItineraryStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Itinerary stop was not found."));
        }

        if (!stop.IsActive)
        {
            return ApplicationResult<ItineraryStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Itinerary stop is already deleted."));
        }

        stop.IsActive = false;
        stop.UpdatedAt = DateTime.UtcNow;
        stop.UpdatedBy = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ItineraryStateResponse>.Success(
            new ItineraryStateResponse("Itinerary stop deleted successfully.", stop.Id, stop.IsActive));
    }
}

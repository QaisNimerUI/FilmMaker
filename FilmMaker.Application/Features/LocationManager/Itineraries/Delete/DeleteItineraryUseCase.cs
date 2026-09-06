using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Delete;

/// <summary>Soft delete: the itinerary and its stops stay in the database with <c>IsActive = false</c>.</summary>
public sealed class DeleteItineraryUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteItineraryUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ItineraryStateResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<ItineraryStateResponse>.Failure(managerResult.Errors.ToArray());
        }

        var itineraryResult = await OwnedItinerary.LoadTrackedAsync(
            _context, id, managerResult.Value!.Id, cancellationToken);

        if (!itineraryResult.IsSuccess)
        {
            return ApplicationResult<ItineraryStateResponse>.Failure(itineraryResult.Errors.ToArray());
        }

        var itinerary = itineraryResult.Value!;

        if (!itinerary.IsActive)
        {
            return ApplicationResult<ItineraryStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Itinerary is already deleted."));
        }

        itinerary.IsActive = false;
        itinerary.UpdatedAt = DateTime.UtcNow;
        itinerary.UpdatedBy = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ItineraryStateResponse>.Success(
            new ItineraryStateResponse("Itinerary deleted successfully.", itinerary.Id, itinerary.IsActive));
    }
}

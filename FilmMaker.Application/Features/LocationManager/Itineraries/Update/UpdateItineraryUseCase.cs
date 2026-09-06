using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Update;

/// <summary>
/// Partial update: only the fields present in the request are changed. A field left out (or sent
/// as <c>null</c>) keeps its current value.
/// </summary>
public sealed record UpdateItineraryRequest(
    string? Title,
    DateOnly? StartDate,
    DateOnly? EndDate);

public sealed class UpdateItineraryUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateItineraryUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ItineraryResponse>> ExecuteAsync(
        long id,
        UpdateItineraryRequest request,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<ItineraryResponse>.Failure(managerResult.Errors.ToArray());
        }

        var itineraryResult = await OwnedItinerary.LoadTrackedAsync(
            _context, id, managerResult.Value!.Id, cancellationToken);

        if (!itineraryResult.IsSuccess)
        {
            return ApplicationResult<ItineraryResponse>.Failure(itineraryResult.Errors.ToArray());
        }

        var itinerary = itineraryResult.Value!;

        if (!itinerary.IsActive)
        {
            return ApplicationResult<ItineraryResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "A deleted itinerary cannot be edited."));
        }

        var validationError = (request.Title is null ? null : ItineraryValidation.Title(request.Title))
            ?? ItineraryValidation.DateRange(
                request.StartDate ?? itinerary.StartDate,
                request.EndDate ?? itinerary.EndDate);

        if (validationError is not null)
        {
            return ApplicationResult<ItineraryResponse>.Failure(validationError);
        }

        if (request.Title is not null)
        {
            itinerary.Title = request.Title.Trim();
        }

        if (request.StartDate is not null)
        {
            itinerary.StartDate = request.StartDate;
        }

        if (request.EndDate is not null)
        {
            itinerary.EndDate = request.EndDate;
        }

        itinerary.UpdatedAt = DateTime.UtcNow;
        itinerary.UpdatedBy = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.Itineraries
            .AsNoTracking()
            .Where(saved => saved.Id == itinerary.Id)
            .Select(ItineraryProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ItineraryResponse>.Success(response);
    }
}

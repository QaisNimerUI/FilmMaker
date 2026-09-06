using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Common;

internal static class OwnedItinerary
{
    /// <summary>
    /// Loads a tracked <see cref="Itinerary"/> by id and confirms it belongs to
    /// <paramref name="locationManagerId"/>. A missing itinerary and one owned by another manager
    /// both return the same <c>NotFound</c>, so ownership is never disclosed. The <c>IsActive</c>
    /// state is not filtered - the caller decides whether an archived itinerary is acceptable.
    /// </summary>
    public static async Task<ApplicationResult<Itinerary>> LoadTrackedAsync(
        IFilmMakerDbContext context,
        long itineraryId,
        long locationManagerId,
        CancellationToken cancellationToken)
    {
        var itinerary = await context.Itineraries
            .FirstOrDefaultAsync(itinerary => itinerary.Id == itineraryId, cancellationToken);

        if (itinerary is null || itinerary.LocationManagerId != locationManagerId)
        {
            return ApplicationResult<Itinerary>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Itinerary was not found."));
        }

        return ApplicationResult<Itinerary>.Success(itinerary);
    }

    /// <summary>
    /// Same as <see cref="LoadTrackedAsync"/>, but also rejects a soft-deleted itinerary with a
    /// <c>Conflict</c>. Used by every write that adds to or edits an itinerary's contents.
    /// </summary>
    public static async Task<ApplicationResult<Itinerary>> LoadActiveTrackedAsync(
        IFilmMakerDbContext context,
        long itineraryId,
        long locationManagerId,
        CancellationToken cancellationToken)
    {
        var result = await LoadTrackedAsync(context, itineraryId, locationManagerId, cancellationToken);

        if (result.IsSuccess && !result.Value!.IsActive)
        {
            return ApplicationResult<Itinerary>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "A deleted itinerary cannot be modified."));
        }

        return result;
    }
}

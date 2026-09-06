using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.GetMine;

/// <summary>Every active itinerary owned by the current location manager, newest first.</summary>
public sealed class GetMyItinerariesUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyItinerariesUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<ItinerarySummaryResponse>>> ExecuteAsync(
        long? projectId,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<ItinerarySummaryResponse>>.Failure(managerResult.Errors.ToArray());
        }

        var query = _context.Itineraries
            .AsNoTracking()
            .Where(itinerary => itinerary.LocationManagerId == managerResult.Value!.Id && itinerary.IsActive);

        if (projectId is not null)
        {
            query = query.Where(itinerary => itinerary.ProjectId == projectId);
        }

        var itineraries = await query
            .OrderByDescending(itinerary => itinerary.CreatedAt)
            .Select(ItineraryProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<ItinerarySummaryResponse>>.Success(itineraries);
    }
}

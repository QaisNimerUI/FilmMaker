using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.CrewMembers.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.CrewMembers.GetList;

/// <summary>Every active crew member on an itinerary the current manager owns.</summary>
public sealed class GetCrewMembersUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetCrewMembersUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<CrewMemberResponse>>> ExecuteAsync(
        long itineraryId,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<CrewMemberResponse>>.Failure(managerResult.Errors.ToArray());
        }

        var itineraryResult = await OwnedItinerary.LoadTrackedAsync(
            _context, itineraryId, managerResult.Value!.Id, cancellationToken);

        if (!itineraryResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<CrewMemberResponse>>.Failure(itineraryResult.Errors.ToArray());
        }

        var crewMembers = await _context.ItineraryCrewMembers
            .AsNoTracking()
            .Where(crewMember => crewMember.ItineraryId == itineraryId && crewMember.IsActive)
            .OrderBy(crewMember => crewMember.Id)
            .Select(CrewMemberProjections.ToResponse)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<CrewMemberResponse>>.Success(crewMembers);
    }
}

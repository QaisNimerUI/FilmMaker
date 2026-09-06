using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.CrewMembers.Delete;

/// <summary>Soft delete of one crew member.</summary>
public sealed class DeleteCrewMemberUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteCrewMemberUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ItineraryStateResponse>> ExecuteAsync(
        long itineraryId,
        long crewMemberId,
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

        var crewMember = await _context.ItineraryCrewMembers
            .FirstOrDefaultAsync(
                crewMember => crewMember.Id == crewMemberId && crewMember.ItineraryId == itineraryId,
                cancellationToken);

        if (crewMember is null)
        {
            return ApplicationResult<ItineraryStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Crew member was not found."));
        }

        if (!crewMember.IsActive)
        {
            return ApplicationResult<ItineraryStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Crew member is already deleted."));
        }

        crewMember.IsActive = false;
        crewMember.UpdatedAt = DateTime.UtcNow;
        crewMember.UpdatedBy = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ItineraryStateResponse>.Success(
            new ItineraryStateResponse("Crew member deleted successfully.", crewMember.Id, crewMember.IsActive));
    }
}

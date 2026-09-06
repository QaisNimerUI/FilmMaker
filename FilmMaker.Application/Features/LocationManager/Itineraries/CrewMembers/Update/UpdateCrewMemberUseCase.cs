using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.CrewMembers.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.CrewMembers.Update;

/// <summary>Partial update: only fields present in the request change.</summary>
public sealed record UpdateCrewMemberRequest(
    string? FullName,
    long? JobTitleId,
    string? PhoneNumber,
    string? Notes);

public sealed class UpdateCrewMemberUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateCrewMemberUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<CrewMemberResponse>> ExecuteAsync(
        long itineraryId,
        long crewMemberId,
        UpdateCrewMemberRequest request,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<CrewMemberResponse>.Failure(managerResult.Errors.ToArray());
        }

        var itineraryResult = await OwnedItinerary.LoadActiveTrackedAsync(
            _context, itineraryId, managerResult.Value!.Id, cancellationToken);

        if (!itineraryResult.IsSuccess)
        {
            return ApplicationResult<CrewMemberResponse>.Failure(itineraryResult.Errors.ToArray());
        }

        var crewMember = await _context.ItineraryCrewMembers
            .FirstOrDefaultAsync(
                crewMember => crewMember.Id == crewMemberId
                    && crewMember.ItineraryId == itineraryId
                    && crewMember.IsActive,
                cancellationToken);

        if (crewMember is null)
        {
            return ApplicationResult<CrewMemberResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Crew member was not found."));
        }

        if (request.FullName is not null)
        {
            var nameError = ItineraryValidation.RequiredText(request.FullName, "fullName");
            if (nameError is not null)
            {
                return ApplicationResult<CrewMemberResponse>.Failure(nameError);
            }

            crewMember.FullName = request.FullName.Trim();
        }

        if (request.JobTitleId is not null)
        {
            var jobTitleExists = await _context.JobTitles
                .AnyAsync(jobTitle => jobTitle.Id == request.JobTitleId && jobTitle.IsActive, cancellationToken);

            if (!jobTitleExists)
            {
                return ApplicationResult<CrewMemberResponse>.Failure(
                    new ApplicationError(ApplicationErrorType.Validation, "Job title was not found or is inactive.", "jobTitleId"));
            }

            crewMember.JobTitleId = request.JobTitleId.Value;
        }

        if (request.PhoneNumber is not null)
        {
            crewMember.PhoneNumber = ItineraryValidation.NormalizeOptionalText(request.PhoneNumber);
        }

        if (request.Notes is not null)
        {
            crewMember.Notes = ItineraryValidation.NormalizeOptionalText(request.Notes);
        }

        crewMember.UpdatedAt = DateTime.UtcNow;
        crewMember.UpdatedBy = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.ItineraryCrewMembers
            .AsNoTracking()
            .Where(saved => saved.Id == crewMember.Id)
            .Select(CrewMemberProjections.ToResponse)
            .FirstAsync(cancellationToken);

        return ApplicationResult<CrewMemberResponse>.Success(response);
    }
}

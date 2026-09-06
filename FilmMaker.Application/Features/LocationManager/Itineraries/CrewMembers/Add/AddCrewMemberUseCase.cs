using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.CrewMembers.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.CrewMembers.Add;

public sealed record AddCrewMemberRequest(
    string FullName,
    long JobTitleId,
    string? PhoneNumber,
    string? Notes);

/// <summary>Adds a crew member to an itinerary the current manager owns.</summary>
public sealed class AddCrewMemberUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public AddCrewMemberUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<CrewMemberResponse>> ExecuteAsync(
        long itineraryId,
        AddCrewMemberRequest request,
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

        var validationError = ItineraryValidation.RequiredText(request.FullName, "fullName");
        if (validationError is not null)
        {
            return ApplicationResult<CrewMemberResponse>.Failure(validationError);
        }

        var jobTitleExists = await _context.JobTitles
            .AnyAsync(jobTitle => jobTitle.Id == request.JobTitleId && jobTitle.IsActive, cancellationToken);

        if (!jobTitleExists)
        {
            return ApplicationResult<CrewMemberResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Job title was not found or is inactive.", "jobTitleId"));
        }

        var currentUserId = _currentUserService.UserId;

        var crewMember = new ItineraryCrewMember
        {
            ItineraryId = itineraryId,
            FullName = request.FullName.Trim(),
            JobTitleId = request.JobTitleId,
            PhoneNumber = ItineraryValidation.NormalizeOptionalText(request.PhoneNumber),
            Notes = ItineraryValidation.NormalizeOptionalText(request.Notes),
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.ItineraryCrewMembers.Add(crewMember);
        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.ItineraryCrewMembers
            .AsNoTracking()
            .Where(saved => saved.Id == crewMember.Id)
            .Select(CrewMemberProjections.ToResponse)
            .FirstAsync(cancellationToken);

        return ApplicationResult<CrewMemberResponse>.Success(response);
    }
}

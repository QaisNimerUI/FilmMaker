using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.JobTitles.Deactivate;

public sealed class DeactivateJobTitleUseCase
{
    private readonly IFilmMakerDbContext _context;

    public DeactivateJobTitleUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<LookupDeactivatedResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var jobTitle = await _context.JobTitles
            .FirstOrDefaultAsync(jobTitle => jobTitle.Id == id && jobTitle.IsActive, cancellationToken);

        if (jobTitle is null)
        {
            return ApplicationResult<LookupDeactivatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Job title was not found or is already inactive."));
        }

        var isInUse = await _context.ItineraryCrewMembers
            .AnyAsync(crewMember => crewMember.JobTitleId == id && crewMember.IsActive, cancellationToken);

        if (isInUse)
        {
            return ApplicationResult<LookupDeactivatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This job title is in use and cannot be deactivated."));
        }

        jobTitle.IsActive = false;
        jobTitle.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<LookupDeactivatedResponse>.Success(
            new LookupDeactivatedResponse("Job title deactivated successfully.", jobTitle.Id, jobTitle.IsActive));
    }
}

using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using FilmMaker.Application.Features.Lookups.JobTitles.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.JobTitles.Update;

/// <summary>
/// Partial update: only the fields present in the request are changed. A field left out (or sent
/// as <c>null</c>) keeps its current value. Send <c>Description</c> as an empty string to clear it.
/// </summary>
public sealed record UpdateJobTitleRequest(string? Name, string? Description);

public sealed class UpdateJobTitleUseCase
{
    private readonly IFilmMakerDbContext _context;

    public UpdateJobTitleUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<JobTitleResponse>> ExecuteAsync(
        long id,
        UpdateJobTitleRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = (request.Name is null ? null : LookupValidation.Name(request.Name, "Job title"))
            ?? LookupValidation.Description(request.Description);

        if (validationError is not null)
        {
            return ApplicationResult<JobTitleResponse>.Failure(validationError);
        }

        var jobTitle = await _context.JobTitles
            .FirstOrDefaultAsync(jobTitle => jobTitle.Id == id && jobTitle.IsActive, cancellationToken);

        if (jobTitle is null)
        {
            return ApplicationResult<JobTitleResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Job title was not found or is inactive."));
        }

        if (request.Name is not null)
        {
            var name = request.Name.Trim();

            var nameTaken = await _context.JobTitles
                .AnyAsync(
                    other => other.Id != id && other.IsActive && other.Name == name,
                    cancellationToken);

            if (nameTaken)
            {
                return ApplicationResult<JobTitleResponse>.Failure(
                    new ApplicationError(ApplicationErrorType.Conflict, "A job title with this name already exists.", "name"));
            }

            jobTitle.Name = name;
        }

        if (request.Description is not null)
        {
            jobTitle.Description = LookupValidation.NormalizeDescription(request.Description);
        }

        jobTitle.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<JobTitleResponse>.Success(new JobTitleResponse(
            jobTitle.Id,
            jobTitle.Name,
            jobTitle.Description,
            jobTitle.IsActive,
            jobTitle.CreatedAt,
            jobTitle.UpdatedAt));
    }
}

using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using FilmMaker.Application.Features.Lookups.JobTitles.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.JobTitles.Create;

public sealed record CreateJobTitleRequest(string Name, string? Description);

public sealed class CreateJobTitleUseCase
{
    private readonly IFilmMakerDbContext _context;

    public CreateJobTitleUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<JobTitleResponse>> ExecuteAsync(
        CreateJobTitleRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = LookupValidation.Name(request.Name, "Job title")
            ?? LookupValidation.Description(request.Description);

        if (validationError is not null)
        {
            return ApplicationResult<JobTitleResponse>.Failure(validationError);
        }

        var name = request.Name.Trim();

        // Name comparison is case-insensitive at the database level (default SQL Server collation).
        var nameTaken = await _context.JobTitles
            .AnyAsync(jobTitle => jobTitle.IsActive && jobTitle.Name == name, cancellationToken);

        if (nameTaken)
        {
            return ApplicationResult<JobTitleResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "A job title with this name already exists.", "name"));
        }

        var jobTitle = new JobTitle
        {
            Name = name,
            Description = LookupValidation.NormalizeDescription(request.Description),
            IsActive = true
        };

        _context.JobTitles.Add(jobTitle);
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

using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using FilmMaker.Application.Features.Lookups.ProjectTypes.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.ProjectTypes.Update;

/// <summary>
/// Partial update: only the fields present in the request are changed. A field left out (or sent
/// as <c>null</c>) keeps its current value. Send <c>Description</c> as an empty string to clear it.
/// </summary>
public sealed record UpdateProjectTypeRequest(string? Name, string? Description);

public sealed class UpdateProjectTypeUseCase
{
    private readonly IFilmMakerDbContext _context;

    public UpdateProjectTypeUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<ProjectTypeResponse>> ExecuteAsync(
        long id,
        UpdateProjectTypeRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = (request.Name is null ? null : LookupValidation.Name(request.Name, "Project type"))
            ?? LookupValidation.Description(request.Description);

        if (validationError is not null)
        {
            return ApplicationResult<ProjectTypeResponse>.Failure(validationError);
        }

        var projectType = await _context.ProjectTypes
            .FirstOrDefaultAsync(projectType => projectType.Id == id && projectType.IsActive, cancellationToken);

        if (projectType is null)
        {
            return ApplicationResult<ProjectTypeResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Project type was not found or is inactive."));
        }

        if (request.Name is not null)
        {
            var name = request.Name.Trim();

            var nameTaken = await _context.ProjectTypes
                .AnyAsync(
                    other => other.Id != id && other.IsActive && other.Name == name,
                    cancellationToken);

            if (nameTaken)
            {
                return ApplicationResult<ProjectTypeResponse>.Failure(
                    new ApplicationError(ApplicationErrorType.Conflict, "A project type with this name already exists.", "name"));
            }

            projectType.Name = name;
        }

        if (request.Description is not null)
        {
            projectType.Description = LookupValidation.NormalizeDescription(request.Description);
        }

        projectType.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ProjectTypeResponse>.Success(new ProjectTypeResponse(
            projectType.Id,
            projectType.Name,
            projectType.Description,
            projectType.IsActive,
            projectType.CreatedAt,
            projectType.UpdatedAt));
    }
}

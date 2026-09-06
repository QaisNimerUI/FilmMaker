using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using FilmMaker.Application.Features.Lookups.ProjectTypes.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.ProjectTypes.Create;

public sealed record CreateProjectTypeRequest(string Name, string? Description);

public sealed class CreateProjectTypeUseCase
{
    private readonly IFilmMakerDbContext _context;

    public CreateProjectTypeUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<ProjectTypeResponse>> ExecuteAsync(
        CreateProjectTypeRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = LookupValidation.Name(request.Name, "Project type")
            ?? LookupValidation.Description(request.Description);

        if (validationError is not null)
        {
            return ApplicationResult<ProjectTypeResponse>.Failure(validationError);
        }

        var name = request.Name.Trim();

        // Name comparison is case-insensitive at the database level (default SQL Server collation).
        var nameTaken = await _context.ProjectTypes
            .AnyAsync(projectType => projectType.IsActive && projectType.Name == name, cancellationToken);

        if (nameTaken)
        {
            return ApplicationResult<ProjectTypeResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "A project type with this name already exists.", "name"));
        }

        var projectType = new ProjectType
        {
            Name = name,
            Description = LookupValidation.NormalizeDescription(request.Description),
            IsActive = true
        };

        _context.ProjectTypes.Add(projectType);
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

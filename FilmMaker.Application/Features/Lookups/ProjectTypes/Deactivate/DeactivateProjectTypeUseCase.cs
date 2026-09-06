using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.ProjectTypes.Deactivate;

public sealed class DeactivateProjectTypeUseCase
{
    private readonly IFilmMakerDbContext _context;

    public DeactivateProjectTypeUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<LookupDeactivatedResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var projectType = await _context.ProjectTypes
            .FirstOrDefaultAsync(projectType => projectType.Id == id && projectType.IsActive, cancellationToken);

        if (projectType is null)
        {
            return ApplicationResult<LookupDeactivatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Project type was not found or is already inactive."));
        }

        var isInUse = await _context.Projects.AnyAsync(project => project.ProjectTypeId == id && project.IsActive, cancellationToken)
            || await _context.ProductionCompanyProductionTypes.AnyAsync(productionType => productionType.ProjectTypeId == id && productionType.IsActive, cancellationToken);

        if (isInUse)
        {
            return ApplicationResult<LookupDeactivatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This project type is in use and cannot be deactivated."));
        }

        projectType.IsActive = false;
        projectType.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<LookupDeactivatedResponse>.Success(
            new LookupDeactivatedResponse("Project type deactivated successfully.", projectType.Id, projectType.IsActive));
    }
}

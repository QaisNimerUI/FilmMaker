using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.Projects.Common;

namespace FilmMaker.Application.Features.ProductionCompany.Projects.Restore;

public sealed class RestoreProjectUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public RestoreProjectUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ProjectStateResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<ProjectStateResponse>.Failure(companyResult.Errors.ToArray());
        }

        var projectResult = await OwnedProject.LoadAsync(_context, id, companyResult.Value!.Id, cancellationToken);
        if (!projectResult.IsSuccess)
        {
            return ApplicationResult<ProjectStateResponse>.Failure(projectResult.Errors.ToArray());
        }

        var project = projectResult.Value!;

        if (project.IsActive)
        {
            return ApplicationResult<ProjectStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Project is already active."));
        }

        project.IsActive = true;
        project.UpdatedAt = DateTime.UtcNow;
        project.UpdatedBy = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ProjectStateResponse>.Success(
            new ProjectStateResponse("Project restored successfully.", project.Id, project.IsActive));
    }
}

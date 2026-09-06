using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.Projects.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.Projects.GetMine;

public enum ProjectListStatus
{
    Active,
    Archived
}

public sealed class GetMyProjectsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyProjectsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<ProjectSummaryResponse>>> ExecuteAsync(
        ProjectListStatus status,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<ProjectSummaryResponse>>.Failure(companyResult.Errors.ToArray());
        }

        var companyId = companyResult.Value!.Id;
        var wantActive = status == ProjectListStatus.Active;

        var projects = await _context.Projects
            .AsNoTracking()
            .Where(project => project.ProductionCompanyId == companyId && project.IsActive == wantActive)
            .OrderByDescending(project => project.CreatedAt)
            .Select(ProjectProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<ProjectSummaryResponse>>.Success(projects);
    }
}

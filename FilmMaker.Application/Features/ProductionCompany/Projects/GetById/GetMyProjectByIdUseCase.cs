using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.Projects.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.Projects.GetById;

public sealed class GetMyProjectByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyProjectByIdUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ProjectDetailResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<ProjectDetailResponse>.Failure(companyResult.Errors.ToArray());
        }

        var companyId = companyResult.Value!.Id;

        var project = await _context.Projects
            .AsNoTracking()
            .Where(project => project.Id == id && project.ProductionCompanyId == companyId)
            .Select(ProjectProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        return project is null
            ? ApplicationResult<ProjectDetailResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Project was not found."))
            : ApplicationResult<ProjectDetailResponse>.Success(project);
    }
}

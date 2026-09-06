using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.GetById;

public sealed class GetMyAssignmentByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyAssignmentByIdUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ProjectAssignmentResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<ProjectAssignmentResponse>.Failure(companyResult.Errors.ToArray());
        }

        var companyId = companyResult.Value!.Id;

        var assignment = await _context.ProjectLocationManagerAssignments
            .AsNoTracking()
            .Where(assignment => assignment.Id == id && assignment.AssignedByProductionCompanyId == companyId)
            .Select(ProjectAssignmentProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        return assignment is null
            ? ApplicationResult<ProjectAssignmentResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Assignment was not found."))
            : ApplicationResult<ProjectAssignmentResponse>.Success(assignment);
    }
}

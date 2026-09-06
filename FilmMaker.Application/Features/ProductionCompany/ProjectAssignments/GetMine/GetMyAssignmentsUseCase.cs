using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.GetMine;

public sealed class GetMyAssignmentsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyAssignmentsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<ProjectAssignmentSummaryResponse>>> ExecuteAsync(
        string? status,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<ProjectAssignmentSummaryResponse>>.Failure(companyResult.Errors.ToArray());
        }

        if (status is not null && !ProjectAssignmentStatuses.IsKnown(status))
        {
            return ApplicationResult<IReadOnlyList<ProjectAssignmentSummaryResponse>>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    $"Status must be one of: {string.Join(", ", ProjectAssignmentStatuses.All)}.",
                    "status"));
        }

        var companyId = companyResult.Value!.Id;

        var query = _context.ProjectLocationManagerAssignments
            .AsNoTracking()
            .Where(assignment => assignment.AssignedByProductionCompanyId == companyId && assignment.IsActive);

        if (status is not null)
        {
            query = query.Where(assignment => assignment.Status == status);
        }

        var assignments = await query
            .OrderByDescending(assignment => assignment.AssignedAt)
            .Select(ProjectAssignmentProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<ProjectAssignmentSummaryResponse>>.Success(assignments);
    }
}

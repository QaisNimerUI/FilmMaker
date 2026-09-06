using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Notifications.Common;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Cancel;

public sealed class CancelAssignmentUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CancelAssignmentUseCase(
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

        var assignmentResult = await OwnedAssignment.LoadAsync(_context, id, companyResult.Value!.Id, cancellationToken);
        if (!assignmentResult.IsSuccess)
        {
            return ApplicationResult<ProjectAssignmentResponse>.Failure(assignmentResult.Errors.ToArray());
        }

        var assignment = assignmentResult.Value!;

        if (!string.Equals(assignment.Status, ProjectAssignmentStatuses.Pending, StringComparison.Ordinal))
        {
            return ApplicationResult<ProjectAssignmentResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Only a pending assignment can be cancelled."));
        }

        var currentUserId = _currentUserService.UserId;

        assignment.Status = ProjectAssignmentStatuses.Cancelled;
        assignment.UpdatedAt = DateTime.UtcNow;
        assignment.UpdatedBy = currentUserId;

        var managerUserId = await _context.LocationManagerProfiles
            .Where(manager => manager.Id == assignment.LocationManagerId)
            .Select(manager => manager.UserId)
            .FirstAsync(cancellationToken);

        NotificationWriter.Add(
            _context,
            managerUserId,
            NotificationTypes.ProjectAssignmentCancelled,
            "Project assignment cancelled",
            "A production company cancelled a project assignment before you responded.",
            NotificationRelatedEntityTypes.ProjectAssignment,
            assignment.Id,
            currentUserId);

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.ProjectLocationManagerAssignments
            .AsNoTracking()
            .Where(saved => saved.Id == assignment.Id)
            .Select(ProjectAssignmentProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ProjectAssignmentResponse>.Success(response);
    }
}

using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Assignments.Common;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.Notifications.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Assignments.Respond;

/// <summary>Optional body for a reject; the reason is surfaced to the assigning production company.</summary>
public sealed record RejectAssignmentRequest(string? RejectionReason);

public sealed class RespondToAssignmentUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public RespondToAssignmentUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<LocationManagerAssignmentResponse>> ExecuteAsync(
        long id,
        AssignmentDecision decision,
        string? rejectionReason,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<LocationManagerAssignmentResponse>.Failure(managerResult.Errors.ToArray());
        }

        var managerId = managerResult.Value!.Id;

        var assignment = await _context.ProjectLocationManagerAssignments
            .Include(assignment => assignment.Project)
            .FirstOrDefaultAsync(
                assignment => assignment.Id == id && assignment.LocationManagerId == managerId,
                cancellationToken);

        if (assignment is null)
        {
            return ApplicationResult<LocationManagerAssignmentResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Assignment was not found."));
        }

        if (!assignment.Project.IsActive)
        {
            return ApplicationResult<LocationManagerAssignmentResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This project has been archived and can no longer be responded to."));
        }

        if (!string.Equals(assignment.Status, ProjectAssignmentStatuses.Pending, StringComparison.Ordinal))
        {
            return ApplicationResult<LocationManagerAssignmentResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This assignment has already been reviewed."));
        }

        var currentUserId = _currentUserService.UserId;
        var now = DateTime.UtcNow;

        assignment.RespondedAt = now;
        assignment.UpdatedAt = now;
        assignment.UpdatedBy = currentUserId;

        string notificationType;
        string notificationTitle;
        string notificationMessage;

        if (decision == AssignmentDecision.Accept)
        {
            assignment.Status = ProjectAssignmentStatuses.Accepted;
            assignment.AcceptedAt = now;
            notificationType = NotificationTypes.ProjectAssignmentAccepted;
            notificationTitle = "Project assignment accepted";
            notificationMessage = "The location manager accepted your project assignment.";
        }
        else
        {
            assignment.Status = ProjectAssignmentStatuses.Rejected;
            assignment.RejectedAt = now;
            assignment.RejectionReason = string.IsNullOrWhiteSpace(rejectionReason) ? null : rejectionReason.Trim();
            notificationType = NotificationTypes.ProjectAssignmentRejected;
            notificationTitle = "Project assignment rejected";
            notificationMessage = "The location manager rejected your project assignment.";
        }

        var companyUserId = await _context.ProductionCompanyProfiles
            .Where(company => company.Id == assignment.AssignedByProductionCompanyId)
            .Select(company => company.UserId)
            .FirstAsync(cancellationToken);

        NotificationWriter.Add(
            _context,
            companyUserId,
            notificationType,
            notificationTitle,
            notificationMessage,
            NotificationRelatedEntityTypes.ProjectAssignment,
            assignment.Id,
            currentUserId);

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.ProjectLocationManagerAssignments
            .AsNoTracking()
            .Where(saved => saved.Id == assignment.Id)
            .Select(LocationManagerAssignmentProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<LocationManagerAssignmentResponse>.Success(response);
    }
}

public enum AssignmentDecision
{
    Accept,
    Reject
}

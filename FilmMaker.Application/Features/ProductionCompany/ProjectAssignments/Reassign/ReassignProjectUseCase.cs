using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Notifications.Common;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Assign;
using FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Reassign;

public sealed class ReassignProjectUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public ReassignProjectUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ProjectAssignmentResponse>> ExecuteAsync(
        long id,
        AssignProjectRequest request,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<ProjectAssignmentResponse>.Failure(companyResult.Errors.ToArray());
        }

        var companyId = companyResult.Value!.Id;
        var currentUserId = _currentUserService.UserId;

        var currentResult = await OwnedAssignment.LoadAsync(_context, id, companyId, cancellationToken);
        if (!currentResult.IsSuccess)
        {
            return ApplicationResult<ProjectAssignmentResponse>.Failure(currentResult.Errors.ToArray());
        }

        var current = currentResult.Value!;

        if (!ProjectAssignmentStatuses.Live.Contains(current.Status))
        {
            return ApplicationResult<ProjectAssignmentResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This assignment is already closed and cannot be reassigned."));
        }

        if (request.LocationManagerId == current.LocationManagerId)
        {
            return ApplicationResult<ProjectAssignmentResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Choose a different location manager.", "locationManagerId"));
        }

        var newManagerUserId = await _context.LocationManagerProfiles
            .Where(manager => manager.Id == request.LocationManagerId && manager.IsActive)
            .Select(manager => (long?)manager.UserId)
            .FirstOrDefaultAsync(cancellationToken);

        if (newManagerUserId is null)
        {
            return ApplicationResult<ProjectAssignmentResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Location manager was not found or is inactive.", "locationManagerId"));
        }

        var previousManagerUserId = await _context.LocationManagerProfiles
            .Where(manager => manager.Id == current.LocationManagerId)
            .Select(manager => manager.UserId)
            .FirstAsync(cancellationToken);

        var now = DateTime.UtcNow;
        var wasAccepted = string.Equals(current.Status, ProjectAssignmentStatuses.Accepted, StringComparison.Ordinal);
        var previousManagerNotificationType = wasAccepted
            ? NotificationTypes.ProjectAssignmentEnded
            : NotificationTypes.ProjectAssignmentCancelled;

        current.Status = wasAccepted ? ProjectAssignmentStatuses.Ended : ProjectAssignmentStatuses.Cancelled;
        if (wasAccepted)
        {
            current.EndedAt = now;
        }

        current.UpdatedAt = now;
        current.UpdatedBy = currentUserId;

        var replacement = new ProjectLocationManagerAssignment
        {
            ProjectId = current.ProjectId,
            LocationManagerId = request.LocationManagerId,
            AssignedByProductionCompanyId = companyId,
            Status = ProjectAssignmentStatuses.Pending,
            AssignmentMessage = RequestValidation.NormalizeOptionalText(request.AssignmentMessage),
            AssignedAt = now,
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.ProjectLocationManagerAssignments.Add(replacement);
        await _context.SaveChangesAsync(cancellationToken);

        NotificationWriter.Add(
            _context,
            previousManagerUserId,
            previousManagerNotificationType,
            "Project reassigned",
            "The production company reassigned this project to another location manager.",
            NotificationRelatedEntityTypes.ProjectAssignment,
            current.Id,
            currentUserId);

        NotificationWriter.Add(
            _context,
            newManagerUserId.Value,
            NotificationTypes.ProjectAssignmentCreated,
            "New project assignment",
            "A production company assigned a project to you.",
            NotificationRelatedEntityTypes.ProjectAssignment,
            replacement.Id,
            currentUserId);

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.ProjectLocationManagerAssignments
            .AsNoTracking()
            .Where(saved => saved.Id == replacement.Id)
            .Select(ProjectAssignmentProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ProjectAssignmentResponse>.Success(response);
    }
}

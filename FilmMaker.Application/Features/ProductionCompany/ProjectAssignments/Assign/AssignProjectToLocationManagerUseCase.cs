using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Notifications.Common;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Assign;

public sealed record AssignProjectRequest(long LocationManagerId, string? AssignmentMessage);

public sealed class AssignProjectToLocationManagerUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public AssignProjectToLocationManagerUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ProjectAssignmentResponse>> ExecuteAsync(
        long projectId,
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

        var projectOwned = await _context.Projects
            .AnyAsync(
                project => project.Id == projectId && project.ProductionCompanyId == companyId && project.IsActive,
                cancellationToken);

        if (!projectOwned)
        {
            return ApplicationResult<ProjectAssignmentResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Project was not found."));
        }

        var managerUserId = await _context.LocationManagerProfiles
            .Where(manager => manager.Id == request.LocationManagerId && manager.IsActive)
            .Select(manager => (long?)manager.UserId)
            .FirstOrDefaultAsync(cancellationToken);

        if (managerUserId is null)
        {
            return ApplicationResult<ProjectAssignmentResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Location manager was not found or is inactive.", "locationManagerId"));
        }

        var hasLiveAssignment = await _context.ProjectLocationManagerAssignments
            .AnyAsync(
                assignment => assignment.ProjectId == projectId
                    && assignment.IsActive
                    && ProjectAssignmentStatuses.Live.Contains(assignment.Status),
                cancellationToken);

        if (hasLiveAssignment)
        {
            return ApplicationResult<ProjectAssignmentResponse>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Conflict,
                    "This project already has an active assignment. Cancel or end it, or use reassign."));
        }

        var now = DateTime.UtcNow;

        var assignment = new ProjectLocationManagerAssignment
        {
            ProjectId = projectId,
            LocationManagerId = request.LocationManagerId,
            AssignedByProductionCompanyId = companyId,
            Status = ProjectAssignmentStatuses.Pending,
            AssignmentMessage = RequestValidation.NormalizeOptionalText(request.AssignmentMessage),
            AssignedAt = now,
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.ProjectLocationManagerAssignments.Add(assignment);
        await _context.SaveChangesAsync(cancellationToken);

        NotificationWriter.Add(
            _context,
            managerUserId.Value,
            NotificationTypes.ProjectAssignmentCreated,
            "New project assignment",
            "A production company assigned a project to you.",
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

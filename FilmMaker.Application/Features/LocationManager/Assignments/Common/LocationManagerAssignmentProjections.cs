using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.LocationManager.Assignments.Common;

internal static class LocationManagerAssignmentProjections
{
    public static readonly Expression<Func<ProjectLocationManagerAssignment, LocationManagerAssignmentSummaryResponse>> ToSummary =
        assignment => new LocationManagerAssignmentSummaryResponse(
            assignment.Id,
            assignment.ProjectId,
            assignment.Project.ProjectName,
            assignment.AssignedByProductionCompany.ProductionCompanyName,
            assignment.Status,
            assignment.AssignedAt);

    public static readonly Expression<Func<ProjectLocationManagerAssignment, LocationManagerAssignmentResponse>> ToDetail =
        assignment => new LocationManagerAssignmentResponse(
            assignment.Id,
            assignment.ProjectId,
            assignment.Project.ProjectName,
            assignment.AssignedByProductionCompany.ProductionCompanyName,
            assignment.Status,
            assignment.AssignmentMessage,
            assignment.AssignedAt,
            assignment.RespondedAt,
            assignment.AcceptedAt,
            assignment.RejectedAt,
            assignment.EndedAt,
            assignment.RejectionReason,
            assignment.CreatedAt,
            assignment.UpdatedAt);

    public static readonly Expression<Func<ProjectLocationManagerAssignment, AssignedProjectResponse>> ToAssignedProject =
        assignment => new AssignedProjectResponse(
            assignment.Project.Id,
            assignment.Project.ProjectName,
            assignment.Project.ProjectTypeId,
            assignment.Project.ProjectType.Name,
            assignment.Project.Description,
            assignment.Project.StartDate,
            assignment.Project.EndDate,
            assignment.Project.Status,
            assignment.Project.IsActive,
            assignment.AssignedByProductionCompany.ProductionCompanyName,
            assignment.Id,
            assignment.Status,
            assignment.Project.CreatedAt,
            assignment.Project.UpdatedAt);
}

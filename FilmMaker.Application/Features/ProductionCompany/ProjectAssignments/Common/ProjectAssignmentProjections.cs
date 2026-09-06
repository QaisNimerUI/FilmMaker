using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Common;

internal static class ProjectAssignmentProjections
{
    public static readonly Expression<Func<ProjectLocationManagerAssignment, ProjectAssignmentSummaryResponse>> ToSummary =
        assignment => new ProjectAssignmentSummaryResponse(
            assignment.Id,
            assignment.ProjectId,
            assignment.Project.ProjectName,
            assignment.LocationManagerId,
            assignment.LocationManager.FullName,
            assignment.Status,
            assignment.AssignedAt,
            assignment.RespondedAt);

    public static readonly Expression<Func<ProjectLocationManagerAssignment, ProjectAssignmentResponse>> ToDetail =
        assignment => new ProjectAssignmentResponse(
            assignment.Id,
            assignment.ProjectId,
            assignment.Project.ProjectName,
            assignment.LocationManagerId,
            assignment.LocationManager.FullName,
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
}

using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.ProductionCompany.Projects.Common;

/// <summary>
/// Single source of truth for the shape of the project read models.
/// </summary>
internal static class ProjectProjections
{
    public static readonly Expression<Func<Project, ProjectResponse>> ToResponse = project => new ProjectResponse(
        project.Id,
        project.ProductionCompanyId,
        project.ProjectTypeId,
        project.ProjectType.Name,
        project.ProjectName,
        project.Description,
        project.StartDate,
        project.EndDate,
        project.Status,
        project.IsActive,
        project.CreatedAt,
        project.UpdatedAt);

    public static readonly Expression<Func<Project, ProjectDetailResponse>> ToDetail = project => new ProjectDetailResponse(
        project.Id,
        project.ProductionCompanyId,
        project.ProjectTypeId,
        project.ProjectType.Name,
        project.ProjectName,
        project.Description,
        project.StartDate,
        project.EndDate,
        project.Status,
        project.IsActive,
        project.CreatedAt,
        project.UpdatedAt,
        new ProjectActivityCounts(
            project.ProjectLocationManagerAssignments.Count(assignment => assignment.IsActive),
            project.BookingRequests.Count(request => request.IsActive),
            project.VisitRequests.Count(request => request.IsActive),
            project.ServiceRequests.Count(request => request.IsActive)));

    public static readonly Expression<Func<Project, ProjectSummaryResponse>> ToSummary = project => new ProjectSummaryResponse(
        project.Id,
        project.ProjectName,
        project.ProjectTypeId,
        project.ProjectType.Name,
        project.StartDate,
        project.EndDate,
        project.Status,
        project.IsActive,
        project.CreatedAt,
        project.UpdatedAt);
}

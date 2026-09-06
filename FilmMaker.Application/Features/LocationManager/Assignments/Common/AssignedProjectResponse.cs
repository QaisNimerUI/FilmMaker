namespace FilmMaker.Application.Features.LocationManager.Assignments.Common;

/// <summary>
/// The project behind an assignment, as seen by the assigned location manager. Carries the
/// assignment context (<see cref="AssignmentId"/> / <see cref="AssignmentStatus"/>) so the
/// manager can tell which assignment this project came through. No internal activity counts.
/// </summary>
public sealed record AssignedProjectResponse(
    long Id,
    string ProjectName,
    long ProjectTypeId,
    string ProjectTypeName,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string Status,
    bool IsActive,
    string ProductionCompanyName,
    long AssignmentId,
    string AssignmentStatus,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

namespace FilmMaker.Application.Features.ProductionCompany.Projects.Common;

public sealed record ProjectActivityCounts(
    int Assignments,
    int BookingRequests,
    int VisitRequests,
    int ServiceRequests);

/// <summary>
/// The project as saved. Returned by create and update.
/// </summary>
public sealed record ProjectResponse(
    long Id,
    long ProductionCompanyId,
    long ProjectTypeId,
    string ProjectTypeName,
    string ProjectName,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string Status,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>
/// The project plus its live activity counts. Returned by the detail read only, where the counts
/// are meaningful.
/// </summary>
public sealed record ProjectDetailResponse(
    long Id,
    long ProductionCompanyId,
    long ProjectTypeId,
    string ProjectTypeName,
    string ProjectName,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string Status,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    ProjectActivityCounts Counts);

namespace FilmMaker.Application.Features.ProductionCompany.Projects.Common;

public sealed record ProjectSummaryResponse(
    long Id,
    string ProjectName,
    long ProjectTypeId,
    string ProjectTypeName,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string Status,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

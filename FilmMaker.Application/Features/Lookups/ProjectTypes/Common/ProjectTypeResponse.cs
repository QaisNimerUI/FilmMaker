namespace FilmMaker.Application.Features.Lookups.ProjectTypes.Common;

public sealed record ProjectTypeResponse(
    long Id,
    string Name,
    string? Description,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

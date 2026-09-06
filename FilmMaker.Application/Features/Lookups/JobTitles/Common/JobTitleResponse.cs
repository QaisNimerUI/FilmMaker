namespace FilmMaker.Application.Features.Lookups.JobTitles.Common;

public sealed record JobTitleResponse(
    long Id,
    string Name,
    string? Description,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

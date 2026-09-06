namespace FilmMaker.Application.Features.Lookups.ServiceTypes.Common;

public sealed record ServiceTypeResponse(
    long Id,
    string Name,
    string? Description,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

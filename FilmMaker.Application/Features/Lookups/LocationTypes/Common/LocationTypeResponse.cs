namespace FilmMaker.Application.Features.Lookups.LocationTypes.Common;

public sealed record LocationTypeResponse(
    long Id,
    string Name,
    string? Description,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

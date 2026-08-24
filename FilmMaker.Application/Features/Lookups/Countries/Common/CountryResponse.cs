namespace FilmMaker.Application.Features.Lookups.Countries.Common;

public sealed record CountryResponse(
    long Id,
    string Name,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

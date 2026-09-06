namespace FilmMaker.Application.Features.Lookups.Cities.Common;

public sealed record CityResponse(
    long Id,
    long CountryId,
    string CountryName,
    string Name,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

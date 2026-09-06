using FilmMaker.Application.Features.LocationOwner.Locations.Media.Common;

namespace FilmMaker.Application.Features.LocationOwner.Locations.Common;

public sealed record LocationResponse(
    long Id,
    long LocationOwnerId,
    long LocationTypeId,
    string LocationTypeName,
    long CityId,
    string CityName,
    string Name,
    string? Description,
    string? Address,
    decimal? Latitude,
    decimal? Longitude,
    decimal? DailyPrice,
    decimal? HourlyPrice,
    bool IsThisLocationPublic,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<LocationMediaResponse> Media);

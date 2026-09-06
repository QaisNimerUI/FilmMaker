namespace FilmMaker.Application.Features.ProductionCompany.Locations.Common;

public sealed record LocationBrowseMediaItem(
    long Id,
    string FileUrl,
    string MediaType,
    int DisplayOrder,
    bool IsPrimary);

/// <summary>
/// Public view of a location used when a production company browses. Owner contact details are
/// deliberately excluded; only the owner's display name is shown.
/// </summary>
public sealed record LocationBrowseResponse(
    long Id,
    string Name,
    long LocationTypeId,
    string LocationTypeName,
    long CityId,
    string CityName,
    long CountryId,
    string CountryName,
    string OwnerName,
    decimal? DailyPrice,
    decimal? HourlyPrice,
    string? PrimaryImageUrl,
    int MediaCount,
    DateTime CreatedAt);

public sealed record LocationBrowseDetailResponse(
    long Id,
    string Name,
    string? Description,
    string? Address,
    long LocationTypeId,
    string LocationTypeName,
    long CityId,
    string CityName,
    long CountryId,
    string CountryName,
    string OwnerName,
    decimal? Latitude,
    decimal? Longitude,
    decimal? DailyPrice,
    decimal? HourlyPrice,
    DateTime CreatedAt,
    IReadOnlyList<LocationBrowseMediaItem> Media);

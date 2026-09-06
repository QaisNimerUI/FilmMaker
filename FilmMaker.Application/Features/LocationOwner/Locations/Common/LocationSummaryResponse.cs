namespace FilmMaker.Application.Features.LocationOwner.Locations.Common;

public sealed record LocationSummaryResponse(
    long Id,
    string Name,
    long LocationTypeId,
    string LocationTypeName,
    long CityId,
    string CityName,
    decimal? DailyPrice,
    decimal? HourlyPrice,
    bool IsThisLocationPublic,
    bool IsActive,
    string? PrimaryImageUrl,
    int MediaCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

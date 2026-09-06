using System.Linq.Expressions;
using FilmMaker.Application.Features.LocationOwner.Locations.Media.Common;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.LocationOwner.Locations.Common;

/// <summary>
/// Single source of truth for the shape of the location read models. Used by every query that
/// returns a location so the detail and list projections never drift apart.
/// </summary>
internal static class LocationProjections
{
    public static readonly Expression<Func<Location, LocationResponse>> ToDetail = location => new LocationResponse(
        location.Id,
        location.LocationOwnerId,
        location.LocationTypeId,
        location.LocationType.Name,
        location.CityId,
        location.City.Name,
        location.Name,
        location.Description,
        location.Address,
        location.Latitude,
        location.Longitude,
        location.DailyPrice,
        location.HourlyPrice,
        location.IsThisLocationPublic,
        location.IsActive,
        location.CreatedAt,
        location.UpdatedAt,
        location.LocationMedia
            .Where(medium => medium.IsActive)
            .OrderByDescending(medium => medium.IsPrimary)
            .ThenBy(medium => medium.DisplayOrder)
            .Select(medium => new LocationMediaResponse(
                medium.Id,
                medium.LocationId,
                medium.FileUrl,
                medium.MediaType,
                medium.DisplayOrder,
                medium.IsPrimary,
                medium.IsActive,
                medium.CreatedAt,
                medium.UpdatedAt))
            .ToList());

    public static readonly Expression<Func<Location, LocationSummaryResponse>> ToSummary = location => new LocationSummaryResponse(
        location.Id,
        location.Name,
        location.LocationTypeId,
        location.LocationType.Name,
        location.CityId,
        location.City.Name,
        location.DailyPrice,
        location.HourlyPrice,
        location.IsThisLocationPublic,
        location.IsActive,
        location.LocationMedia
            .Where(medium => medium.IsActive)
            .OrderByDescending(medium => medium.IsPrimary)
            .ThenBy(medium => medium.DisplayOrder)
            .Select(medium => medium.FileUrl)
            .FirstOrDefault(),
        location.LocationMedia.Count(medium => medium.IsActive),
        location.CreatedAt,
        location.UpdatedAt);
}

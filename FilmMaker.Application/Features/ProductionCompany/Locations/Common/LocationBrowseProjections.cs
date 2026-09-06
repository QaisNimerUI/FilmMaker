using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.ProductionCompany.Locations.Common;

internal static class LocationBrowseProjections
{
    public static readonly Expression<Func<Location, LocationBrowseResponse>> ToSummary = location => new LocationBrowseResponse(
        location.Id,
        location.Name,
        location.LocationTypeId,
        location.LocationType.Name,
        location.CityId,
        location.City.Name,
        location.City.CountryId,
        location.City.Country.Name,
        location.LocationOwner.FullName,
        location.DailyPrice,
        location.HourlyPrice,
        location.LocationMedia
            .Where(medium => medium.IsActive)
            .OrderByDescending(medium => medium.IsPrimary)
            .ThenBy(medium => medium.DisplayOrder)
            .Select(medium => medium.FileUrl)
            .FirstOrDefault(),
        location.LocationMedia.Count(medium => medium.IsActive),
        location.CreatedAt);

    public static readonly Expression<Func<Location, LocationBrowseDetailResponse>> ToDetail = location => new LocationBrowseDetailResponse(
        location.Id,
        location.Name,
        location.Description,
        location.Address,
        location.LocationTypeId,
        location.LocationType.Name,
        location.CityId,
        location.City.Name,
        location.City.CountryId,
        location.City.Country.Name,
        location.LocationOwner.FullName,
        location.Latitude,
        location.Longitude,
        location.DailyPrice,
        location.HourlyPrice,
        location.CreatedAt,
        location.LocationMedia
            .Where(medium => medium.IsActive)
            .OrderByDescending(medium => medium.IsPrimary)
            .ThenBy(medium => medium.DisplayOrder)
            .Select(medium => new LocationBrowseMediaItem(
                medium.Id,
                medium.FileUrl,
                medium.MediaType,
                medium.DisplayOrder,
                medium.IsPrimary))
            .ToList());
}

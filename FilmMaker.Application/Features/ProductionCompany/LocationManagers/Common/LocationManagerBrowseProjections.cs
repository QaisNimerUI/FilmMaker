using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.ProductionCompany.LocationManagers.Common;

internal static class LocationManagerBrowseProjections
{
    public static readonly Expression<Func<LocationManagerProfile, LocationManagerBrowseResponse>> ToSummary =
        manager => new LocationManagerBrowseResponse(
            manager.Id,
            manager.FullName,
            manager.YearsOfExperience,
            manager.CommissionPercentage,
            manager.Rating,
            manager.LocationManagerCities.Count(city => city.IsActive));

    public static readonly Expression<Func<LocationManagerProfile, LocationManagerBrowseDetailResponse>> ToDetail =
        manager => new LocationManagerBrowseDetailResponse(
            manager.Id,
            manager.FullName,
            manager.YearsOfExperience,
            manager.CommissionPercentage,
            manager.Rating,
            manager.Bio,
            manager.LocationManagerCities
                .Where(city => city.IsActive)
                .OrderBy(city => city.City.Name)
                .Select(city => new LocationManagerCityRef(city.CityId, city.City.Name))
                .ToList());
}

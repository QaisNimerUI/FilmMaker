namespace FilmMaker.Application.Features.ProductionCompany.LocationManagers.Common;

public sealed record LocationManagerCityRef(long CityId, string CityName);

public sealed record LocationManagerBrowseResponse(
    long Id,
    string FullName,
    int? YearsOfExperience,
    decimal? CommissionPercentage,
    decimal? Rating,
    int CoveredCityCount);

public sealed record LocationManagerBrowseDetailResponse(
    long Id,
    string FullName,
    int? YearsOfExperience,
    decimal? CommissionPercentage,
    decimal? Rating,
    string? Bio,
    IReadOnlyList<LocationManagerCityRef> CoveredCities);

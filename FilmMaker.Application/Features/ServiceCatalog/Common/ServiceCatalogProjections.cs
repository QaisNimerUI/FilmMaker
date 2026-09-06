using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.ServiceCatalog.Common;

/// <summary>
/// Read shape for the buyer-facing service catalog. Only active services whose provider is also
/// active are ever projected; only active images and covered cities are included.
/// </summary>
internal static class ServiceCatalogProjections
{
    public static readonly Expression<Func<Service, ServiceCatalogSummaryResponse>> ToSummary =
        service => new ServiceCatalogSummaryResponse(
            service.Id,
            service.Name,
            service.ServiceTypeId,
            service.ServiceType.Name,
            service.StartingPrice,
            service.ServiceImages
                .Where(image => image.IsActive && image.IsPrimary)
                .Select(image => image.ImageUrl)
                .FirstOrDefault(),
            service.ServiceProviderId,
            service.ServiceProvider.FullName);

    public static readonly Expression<Func<Service, ServiceCatalogDetailResponse>> ToDetail =
        service => new ServiceCatalogDetailResponse(
            service.Id,
            service.Name,
            service.ServiceTypeId,
            service.ServiceType.Name,
            service.Description,
            service.StartingPrice,
            service.CreatedAt,
            new ServiceCatalogProvider(
                service.ServiceProvider.Id,
                service.ServiceProvider.FullName,
                service.ServiceProvider.Description,
                service.ServiceProvider.ServiceTypeId,
                service.ServiceProvider.ServiceType.Name,
                service.ServiceProvider.StartingPrice,
                service.ServiceProvider.ServiceProviderCities
                    .Where(city => city.IsActive)
                    .OrderBy(city => city.City.Name)
                    .Select(city => new ServiceCatalogCity(city.CityId, city.City.Name))
                    .ToList()),
            service.ServiceImages
                .Where(image => image.IsActive)
                .OrderBy(image => image.DisplayOrder)
                .Select(image => new ServiceCatalogImage(
                    image.Id,
                    image.ImageUrl,
                    image.DisplayOrder,
                    image.IsPrimary))
                .ToList());
}

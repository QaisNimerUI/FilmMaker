using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.ServiceProvider.Services.Common;

/// <summary>Single source of truth for the read shape of a service. Only active images are projected.</summary>
internal static class ServiceProjections
{
    public static readonly Expression<Func<Service, ServiceSummaryResponse>> ToSummary =
        service => new ServiceSummaryResponse(
            service.Id,
            service.Name,
            service.ServiceTypeId,
            service.ServiceType.Name,
            service.StartingPrice,
            service.ServiceImages.Count(image => image.IsActive),
            service.IsActive,
            service.CreatedAt);

    public static readonly Expression<Func<Service, ServiceResponse>> ToDetail =
        service => new ServiceResponse(
            service.Id,
            service.ServiceProviderId,
            service.Name,
            service.ServiceTypeId,
            service.ServiceType.Name,
            service.Description,
            service.StartingPrice,
            service.IsActive,
            service.CreatedAt,
            service.UpdatedAt,
            service.ServiceImages
                .Where(image => image.IsActive)
                .OrderBy(image => image.DisplayOrder)
                .Select(image => new ServiceImageResponse(
                    image.Id,
                    image.ServiceId,
                    image.ImageUrl,
                    image.DisplayOrder,
                    image.IsPrimary,
                    image.CreatedAt,
                    image.UpdatedAt))
                .ToList());

    public static ServiceImageResponse ToImageResponse(ServiceImage image)
    {
        return new ServiceImageResponse(
            image.Id,
            image.ServiceId,
            image.ImageUrl,
            image.DisplayOrder,
            image.IsPrimary,
            image.CreatedAt,
            image.UpdatedAt);
    }
}

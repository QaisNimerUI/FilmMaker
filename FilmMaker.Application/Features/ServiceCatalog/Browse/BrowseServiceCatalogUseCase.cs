using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ServiceCatalog.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceCatalog.Browse;

public sealed record ServiceCatalogFilter(
    long? ServiceTypeId,
    long? CityId,
    decimal? MaxPrice,
    string? Keyword);

/// <summary>
/// Buyer-facing catalog browse. Shared by production companies and location managers - the check
/// is identical (an authenticated buyer role), so there is one endpoint, not one per role. Returns
/// active services whose provider is also active.
/// </summary>
public sealed class BrowseServiceCatalogUseCase
{
    private readonly IFilmMakerDbContext _context;

    public BrowseServiceCatalogUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<IReadOnlyList<ServiceCatalogSummaryResponse>>> ExecuteAsync(
        ServiceCatalogFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _context.Services
            .AsNoTracking()
            .Where(service => service.IsActive && service.ServiceProvider.IsActive);

        if (filter.ServiceTypeId is not null)
        {
            query = query.Where(service => service.ServiceTypeId == filter.ServiceTypeId);
        }

        if (filter.CityId is not null)
        {
            query = query.Where(service => service.ServiceProvider.ServiceProviderCities
                .Any(city => city.IsActive && city.CityId == filter.CityId));
        }

        if (filter.MaxPrice is not null)
        {
            query = query.Where(service => service.StartingPrice != null && service.StartingPrice <= filter.MaxPrice);
        }

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword.Trim();
            query = query.Where(service =>
                service.Name.Contains(keyword)
                || (service.Description != null && service.Description.Contains(keyword))
                || service.ServiceProvider.FullName.Contains(keyword));
        }

        var services = await query
            .OrderByDescending(service => service.CreatedAt)
            .Select(ServiceCatalogProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<ServiceCatalogSummaryResponse>>.Success(services);
    }
}

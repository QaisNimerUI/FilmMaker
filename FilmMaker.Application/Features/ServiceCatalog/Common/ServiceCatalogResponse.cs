namespace FilmMaker.Application.Features.ServiceCatalog.Common;

/// <summary>Row shape for the buyer-facing catalog browse (production company / location manager).</summary>
public sealed record ServiceCatalogSummaryResponse(
    long Id,
    string Name,
    long ServiceTypeId,
    string ServiceTypeName,
    decimal? StartingPrice,
    string? PrimaryImageUrl,
    long ServiceProviderId,
    string ServiceProviderName);

public sealed record ServiceCatalogCity(long Id, string Name);

public sealed record ServiceCatalogImage(
    long Id,
    string ImageUrl,
    int DisplayOrder,
    bool IsPrimary);

/// <summary>Public-facing provider details shown on a service. No IBAN or other private fields.</summary>
public sealed record ServiceCatalogProvider(
    long Id,
    string FullName,
    string? Description,
    long ServiceTypeId,
    string ServiceTypeName,
    decimal? StartingPrice,
    IReadOnlyList<ServiceCatalogCity> Cities);

public sealed record ServiceCatalogDetailResponse(
    long Id,
    string Name,
    long ServiceTypeId,
    string ServiceTypeName,
    string? Description,
    decimal? StartingPrice,
    DateTime CreatedAt,
    ServiceCatalogProvider Provider,
    IReadOnlyList<ServiceCatalogImage> Images);

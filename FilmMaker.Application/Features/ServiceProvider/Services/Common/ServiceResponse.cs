namespace FilmMaker.Application.Features.ServiceProvider.Services.Common;

/// <summary>Row shape for the provider's "my services" list.</summary>
public sealed record ServiceSummaryResponse(
    long Id,
    string Name,
    long ServiceTypeId,
    string ServiceTypeName,
    decimal? StartingPrice,
    int ImageCount,
    bool IsActive,
    DateTime CreatedAt);

/// <summary>One image attached to a service.</summary>
public sealed record ServiceImageResponse(
    long Id,
    long ServiceId,
    string ImageUrl,
    int DisplayOrder,
    bool IsPrimary,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>Full service detail, images included and ordered by display order.</summary>
public sealed record ServiceResponse(
    long Id,
    long ServiceProviderId,
    string Name,
    long ServiceTypeId,
    string ServiceTypeName,
    string? Description,
    decimal? StartingPrice,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<ServiceImageResponse> Images);

/// <summary>Returned by the soft-delete endpoints for a service or one of its images.</summary>
public sealed record ServiceStateResponse(string Message, long Id, bool IsActive);

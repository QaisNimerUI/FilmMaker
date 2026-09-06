namespace FilmMaker.Application.Features.LocationOwner.Locations.Media.Common;

public sealed record LocationMediaResponse(
    long Id,
    long LocationId,
    string FileUrl,
    string MediaType,
    int DisplayOrder,
    bool IsPrimary,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

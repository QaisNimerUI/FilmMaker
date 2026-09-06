using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.LocationOwner.Locations.Media.Common;

internal static class LocationMediaMapping
{
    public static LocationMediaResponse ToResponse(LocationMedium medium)
    {
        return new LocationMediaResponse(
            medium.Id,
            medium.LocationId,
            medium.FileUrl,
            medium.MediaType,
            medium.DisplayOrder,
            medium.IsPrimary,
            medium.IsActive,
            medium.CreatedAt,
            medium.UpdatedAt);
    }
}

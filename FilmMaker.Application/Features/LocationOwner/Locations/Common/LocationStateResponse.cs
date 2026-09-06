namespace FilmMaker.Application.Features.LocationOwner.Locations.Common;

public sealed record LocationStateResponse(
    string Message,
    long Id,
    bool IsActive);

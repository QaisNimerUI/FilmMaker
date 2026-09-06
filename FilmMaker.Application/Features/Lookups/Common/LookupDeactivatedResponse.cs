namespace FilmMaker.Application.Features.Lookups.Common;

public sealed record LookupDeactivatedResponse(
    string Message,
    long Id,
    bool IsActive);

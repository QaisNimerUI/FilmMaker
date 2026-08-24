namespace FilmMaker.Application.Features.Profiles.Common;

public sealed record ProfileUpdatedResponse(
    string Message,
    long ProfileId,
    long UserId,
    string Role);

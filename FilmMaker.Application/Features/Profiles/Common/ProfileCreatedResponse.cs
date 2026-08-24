namespace FilmMaker.Application.Features.Profiles.Common;

public sealed record ProfileCreatedResponse(
    string Message,
    long ProfileId,
    long UserId,
    string Role);

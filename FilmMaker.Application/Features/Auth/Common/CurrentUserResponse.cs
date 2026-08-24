namespace FilmMaker.Application.Features.Auth.Common;

public sealed record CurrentUserResponse(
    long UserId,
    string? Role,
    bool IsAuthenticated);

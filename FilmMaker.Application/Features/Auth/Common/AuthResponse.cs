namespace FilmMaker.Application.Features.Auth.Common;

public sealed record AuthResponse(
    long UserId,
    string Email,
    string PhoneNumber,
    string Role,
    bool IsVerified,
    string Token);

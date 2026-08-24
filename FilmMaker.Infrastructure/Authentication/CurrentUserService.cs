using System.Security.Claims;
using FilmMaker.Application.Abstractions.Authentication;
using Microsoft.AspNetCore.Http;

namespace FilmMaker.Infrastructure.Authentication;

public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public long UserId
    {
        get
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User
                .FindFirstValue(ClaimTypes.NameIdentifier);

            return long.TryParse(userIdClaim, out var userId) ? userId : 0;
        }
    }

    public string? Role => _httpContextAccessor.HttpContext?.User
        .FindFirstValue(ClaimTypes.Role);

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated == true;
}

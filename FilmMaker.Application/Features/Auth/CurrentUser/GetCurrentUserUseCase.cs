using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Features.Auth.Common;

namespace FilmMaker.Application.Features.Auth.CurrentUser;

public sealed class GetCurrentUserUseCase
{
    private readonly ICurrentUserService _currentUserService;

    public GetCurrentUserUseCase(ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
    }

    public CurrentUserResponse Execute()
    {
        return new CurrentUserResponse(
            _currentUserService.UserId,
            _currentUserService.Role,
            _currentUserService.IsAuthenticated);
    }
}

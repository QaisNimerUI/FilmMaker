using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Auth.Common;
using FilmMaker.Application.Features.Auth.CurrentUser;
using FilmMaker.Application.Features.Auth.Login;
using FilmMaker.Application.Features.Auth.Signup;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.Auth;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly SignupUseCase _signup;
    private readonly LoginUseCase _login;
    private readonly GetCurrentUserUseCase _getCurrentUser;

    public AuthController(
        SignupUseCase signup,
        LoginUseCase login,
        GetCurrentUserUseCase getCurrentUser)
    {
        _signup = signup;
        _login = login;
        _getCurrentUser = getCurrentUser;
    }

    [HttpPost("signup")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Signup(
        SignupRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _signup.ExecuteAsync(request, cancellationToken);

        return ToAuthActionResult(result);
    }

    [HttpGet("current-user")]
    [Authorize]
    public ActionResult<CurrentUserResponse> GetCurrentUser()
    {
        return Ok(_getCurrentUser.Execute());
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _login.ExecuteAsync(request, cancellationToken);

        return ToAuthActionResult(result);
    }

    private ActionResult<AuthResponse> ToAuthActionResult(
        ApplicationResult<AuthResponse> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        var firstError = result.Errors[0];

        return firstError.Type switch
        {
            ApplicationErrorType.Unauthorized => Unauthorized(new { firstError.Message }),
            ApplicationErrorType.Forbidden => Forbid(),
            ApplicationErrorType.Conflict => Conflict(new { firstError.Message }),
            ApplicationErrorType.NotFound => NotFound(new { firstError.Message }),
            ApplicationErrorType.Validation => ToValidationProblem(result.Errors),
            _ => BadRequest(new { firstError.Message })
        };
    }

    private ActionResult<AuthResponse> ToValidationProblem(
        IReadOnlyList<ApplicationError> errors)
    {
        foreach (var error in errors)
        {
            ModelState.AddModelError(error.Field ?? string.Empty, error.Message);
        }

        return ValidationProblem(ModelState);
    }
}

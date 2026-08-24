using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Auth.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Auth.Login;

public sealed record LoginRequest(
    string Email,
    string Password);

public sealed class LoginUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly IPasswordHash _passwordHash;
    private readonly IJwtGenerator _jwtGenerator;

    public LoginUseCase(
        IFilmMakerDbContext context,
        IPasswordHash passwordHash,
        IJwtGenerator jwtGenerator)
    {
        _context = context;
        _passwordHash = passwordHash;
        _jwtGenerator = jwtGenerator;
    }

    public async Task<ApplicationResult<AuthResponse>> ExecuteAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var validationErrors = AuthValidation.Login(request);
        if (validationErrors.Count > 0)
        {
            return ApplicationResult<AuthResponse>.Failure(validationErrors.ToArray());
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _context.Users
            .FirstOrDefaultAsync(
                user => user.Email == normalizedEmail && user.IsActive,
                cancellationToken);

        if (user is null || !_passwordHash.IsHashed(user.Password, request.Password))
        {
            return ApplicationResult<AuthResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Unauthorized, "Invalid email or password."));
        }

        return ApplicationResult<AuthResponse>.Success(CreateAuthResponse(user));
    }

    private AuthResponse CreateAuthResponse(User user)
    {
        return new AuthResponse(
            user.Id,
            user.Email,
            user.PhoneNumber,
            user.Role,
            user.IsVerified,
            _jwtGenerator.GenerateToken(user));
    }
}

using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Auth.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Auth.Signup;

public sealed record SignupRequest(
    string Email,
    string Password,
    string PhoneNumber,
    string Role);

public sealed class SignupUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly IPasswordHash _passwordHash;
    private readonly IJwtGenerator _jwtGenerator;

    public SignupUseCase(
        IFilmMakerDbContext context,
        IPasswordHash passwordHash,
        IJwtGenerator jwtGenerator)
    {
        _context = context;
        _passwordHash = passwordHash;
        _jwtGenerator = jwtGenerator;
    }

    public async Task<ApplicationResult<AuthResponse>> ExecuteAsync(
        SignupRequest request,
        CancellationToken cancellationToken)
    {
        var validationErrors = AuthValidation.Signup(request);
        if (validationErrors.Count > 0)
        {
            return ApplicationResult<AuthResponse>.Failure(validationErrors.ToArray());
        }

        var normalizedRole = UserRoles.NormalizePublicSignupRole(request.Role.Trim());
        if (normalizedRole is null)
        {
            return ApplicationResult<AuthResponse>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    "Role must be one of: LocationManager, LocationOwner, ProductionCompany, ServiceProvider.",
                    nameof(request.Role)));
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var emailExists = await _context.Users
            .AnyAsync(user => user.Email == normalizedEmail, cancellationToken);

        if (emailExists)
        {
            return ApplicationResult<AuthResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Email is already registered.", nameof(request.Email)));
        }

        var user = new User
        {
            Email = normalizedEmail,
            Password = _passwordHash.Hash(request.Password),
            PhoneNumber = request.PhoneNumber.Trim(),
            Role = normalizedRole,
            IsVerified = false,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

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

# Infrastructure Authentication

This folder contains Infrastructure implementations for authentication-related Application abstractions.

## Current Files

- `CurrentUserService.cs`
- `JwtTokenGenerator.cs`
- `PasswordHasher.cs`

## `CurrentUserService.cs`

Class:

- `CurrentUserService`

Implements:

- `ICurrentUserService`

Purpose:

- Reads the current authenticated user from the active HTTP request.

Dependency:

- `IHttpContextAccessor`

Values exposed:

- `UserId`
- `Role`
- `IsAuthenticated`

Claim mapping:

- `UserId` is read from `ClaimTypes.NameIdentifier`.
- `Role` is read from `ClaimTypes.Role`.
- `IsAuthenticated` is read from `HttpContext.User.Identity.IsAuthenticated`.

Meaning:

- Application/API code can use `ICurrentUserService` instead of trusting `UserId` values sent by request bodies.
- This is important for ownership and role-based authorization in the next business workflow APIs.

## `JwtTokenGenerator.cs`

Class:

- `JwtTokenGenerator`

Implements:

- `IJwtGenerator`

Purpose:

- Generates JWT access tokens for a `User`.

Dependencies:

- `IOptions<JwtSettings>`

Settings used:

- `JwtSettings.Secret`
- `JwtSettings.Issuer`
- `JwtSettings.Audience`
- `JwtSettings.ExpirationMinutes`

Claims generated:

- `JwtRegisteredClaimNames.Sub`: user id
- `JwtRegisteredClaimNames.Email`: user email
- `ClaimTypes.NameIdentifier`: user id
- `ClaimTypes.Role`: user role

Signing:

- Uses `SymmetricSecurityKey`.
- Uses `SecurityAlgorithms.HmacSha256`.

Expiration:

- Uses `DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes)`.

Meaning:

- JWT creation is already implemented.
- Application code should use `IJwtGenerator` instead of creating JWTs directly.

## `PasswordHasher.cs`

Class:

- `PasswordHasher`

Implements:

- `IPasswordHash`

Purpose:

- Hashes plain text passwords.
- Verifies plain text passwords against stored hashed passwords.

Implementation:

- Uses `Microsoft.AspNetCore.Identity.PasswordHasher<object>`.

Methods:

- `Hash(string Password)`
- `IsHashed(string HashedPassword, string Password)`

Verification behavior:

- Returns `true` when verification result is:
  - `PasswordVerificationResult.Success`
  - `PasswordVerificationResult.SuccessRehashNeeded`

Meaning:

- Password hashing is already implemented.
- Application code should use `IPasswordHash` instead of using `PasswordHasher<object>` directly.

## Related Infrastructure Registration

These services are registered in:

- `FilmMaker.Infrastructure\DependencyInjection.cs`

Registered mappings:

- `IPasswordHash` -> `PasswordHasher`
- `IJwtGenerator` -> `JwtTokenGenerator`
- `ICurrentUserService` -> `CurrentUserService`

Other related registration:

- `IHttpContextAccessor`

JWT Bearer authentication is also configured in `DependencyInjection.cs`.

## Current Status

This folder contains current-user claim reading, JWT generation, and password hashing implementation.

It does not contain:

- Auth controllers
- Login use cases
- Signup use cases
- Refresh token logic

Those should be handled in the proper API/Application locations when building the Auth workflow.

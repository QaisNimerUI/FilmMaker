# Auth Use Cases

This folder contains Application-layer use cases for authentication APIs.

Controllers under `FilmMaker\Controllers\Auth` must stay thin. They should only handle HTTP routing, authorization attributes, call Application use cases, and map Application results to HTTP responses.

## Current Use Cases

### Signup

Path:

- `Signup\SignupUseCase.cs`

Responsibilities:

- Validate signup input.
- Normalize email.
- Validate public signup role.
- Reject duplicate email.
- Hash password through `IPasswordHash`.
- Create `User`.
- Generate JWT through `IJwtGenerator`.

### Login

Path:

- `Login\LoginUseCase.cs`

Responsibilities:

- Validate login input.
- Normalize email.
- Load active user.
- Verify password through `IPasswordHash`.
- Generate JWT through `IJwtGenerator`.

### Current User

Path:

- `CurrentUser\GetCurrentUserUseCase.cs`

Responsibilities:

- Read `UserId`, `Role`, and `IsAuthenticated` through `ICurrentUserService`.

## Architecture Rule

Auth controllers should not:

- Inject `IFilmMakerDbContext`.
- Query EF Core directly.
- Hash passwords directly.
- Generate JWT tokens directly.
- Create `User` entities directly.
- Save database changes directly.
- Hold auth input validation helpers.

Those responsibilities belong to Application auth use cases.

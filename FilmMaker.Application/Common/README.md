# Application Common

This folder contains shared Application-level types that are not tied to one business workflow.

## Current Structure

Current subfolders:

- `Results`
- `Settings`
- `Security`

## `Results`

This folder contains shared Application result types.

### `ApplicationResult.cs`

Defines a small result model used by Application use cases to return either:

- a successful value
- one or more structured errors

Types:

- `ApplicationResult<T>`
- `ApplicationError`
- `ApplicationErrorType`

Current error types:

- `Validation`
- `Unauthorized`
- `Forbidden`
- `Conflict`
- `NotFound`

Current meaning:

- Application use cases return structured results without depending on ASP.NET Core HTTP response types.
- Controllers translate these results into HTTP responses such as `Ok`, `ValidationProblem`, `Conflict`, `NotFound`, `Unauthorized`, or `Forbid`.

## `Settings`

This folder contains strongly typed configuration objects used by the application and infrastructure setup.

### `JwtSettings.cs`

Defines the strongly typed configuration object for JWT.

Class:

- `JwtSettings`

Section name:

- `Jwt`

Properties:

- `Secret`
- `Issuer`
- `Audience`
- `ExpirationMinutes`

Current meaning:

- `Secret` is used to sign JWT tokens.
- `Issuer` is used as the expected token issuer.
- `Audience` is used as the expected token audience.
- `ExpirationMinutes` controls token lifetime.

Where it is used:

- `FilmMaker.Infrastructure\DependencyInjection.cs` binds the `Jwt` configuration section to `JwtSettings`.
- `FilmMaker.Infrastructure\Authentication\JwtTokenGenerator.cs` uses `JwtSettings` to generate tokens.
- JWT Bearer authentication uses these settings to validate incoming tokens.

## Current Status

This folder currently contains shared Application results, JWT configuration, and shared security constants.

It does not contain shared result objects, validation helpers, constants, exceptions, pagination models, or response wrappers yet.

If any of those are added later, they should be documented here and kept generic enough for Application-wide reuse.

## `Security`

This folder contains shared security-related constants and helpers.

### `UserRoles.cs`

Defines the system role names used by JWT authorization and authentication logic.

Roles:

- `Admin`
- `LocationManager`
- `LocationOwner`
- `ProductionCompany`
- `ServiceProvider`

Public signup roles:

- `LocationManager`
- `LocationOwner`
- `ProductionCompany`
- `ServiceProvider`

Current meaning:

- `Admin` exists as a role constant for authorization.
- Public Admin signup is not enabled because Admin registration is not defined in the project documents.
- Controllers should use these constants instead of repeating role strings manually.

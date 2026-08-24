# Existing Scaffolding And JWT Overview

This document explains what currently exists in the selected Film Maker class libraries and folders.

It is based on the current code under these paths:

- `FilmMaker\Controllers`
- `FilmMaker.Application\Abstractions`
- `FilmMaker.Application\Common`
- `FilmMaker.Domain\Models`
- `FilmMaker.Infrastructure\Authentication`
- `FilmMaker.Infrastructure\Persistence`

## High-Level Status

The project already has:

- .NET 8 API project.
- Clean Architecture-style separation between API, Application, Domain, and Infrastructure.
- EF Core database scaffolding for the Film Maker database.
- Domain model classes generated for the database tables.
- EF Core configuration classes for the database tables and relationships.
- `IFilmMakerDbContext` abstraction in the Application layer.
- SQL Server `FilmMakerDbContext` implementation in Infrastructure.
- JWT settings object.
- JWT token generator abstraction and implementation.
- Password hashing abstraction and implementation.
- Asset file storage abstraction and local `wwwroot/assets` implementation for uploaded profile assets.
- Infrastructure dependency injection that registers DbContext, JWT authentication, authorization, password hashing, and token generation.
- Swagger Bearer security setup in the API project.

The selected folders do not currently contain business APIs for the workflow modules. The visible controller is only a database connection status controller.

## API Project: `FilmMaker\Controllers`

Current files:

- `DBConnectionStatusController.cs`

### `DBConnectionStatusController`

Purpose:

- Provides a test endpoint to confirm the API can reach the database through `IFilmMakerDbContext`.

Route:

- Controller route: `api/[controller]`
- Action route: `GET api/DBConnectionStatus/DBConnectionStatus`

What it does:

- Injects `IFilmMakerDbContext`.
- Reads the first record from `Countries` using `AsNoTracking()`.
- Returns:
  - confirmation message
  - runtime implementation type of the injected context
  - whether a country record was found
  - the returned country record

Meaning:

- This confirms the Application abstraction is wired to the Infrastructure EF Core implementation.
- This is a scaffolding/test endpoint, not a business workflow API.

## Application Layer: `FilmMaker.Application\Abstractions`

Current folders:

- `Authentication`
- `Persistence`
- `Storage`

### Authentication Abstractions

Files:

- `ICurrentUserService.cs`
- `IJwtGenerator.cs`
- `IPasswordHash.cs`

#### `ICurrentUserService`

Defines the contract for reading the current authenticated user:

- `UserId`
- `Role`
- `IsAuthenticated`

Current status:

- The interface exists.
- No implementation was found in the inspected paths.

Meaning:

- Future use cases can depend on this abstraction instead of directly reading HTTP claims.
- An implementation still needs to be confirmed or added before use cases rely on it.

#### `IJwtGenerator`

Defines JWT token generation:

- `GenerateToken(User user)`

Meaning:

- Application code can request token generation without depending on JWT infrastructure details.

#### `IPasswordHash`

Defines password hashing and verification:

- `Hash(string Password)`
- `IsHashed(string HashedPassword, string Password)`

Meaning:

- Application code can hash and verify passwords without depending directly on ASP.NET Identity password hasher.

### Persistence Abstractions

File:

- `IFilmMakerDbContext.cs`

#### `IFilmMakerDbContext`

Defines the Application-facing EF Core context contract.

It exposes `DbSet<T>` properties for the database models, including:

- User/profile tables
- Lookup tables
- Location tables
- Project and assignment tables
- Booking and visit request tables
- Contract/payment/escrow/cancellation tables
- Service marketplace tables
- Itinerary tables
- Conversation/message/notification/moderation tables
- Verification request table

It also exposes:

- `Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)`

Meaning:

- Application use cases can access EF Core directly through `IFilmMakerDbContext`.
- This matches the project README guidance: direct EF Core access through `IFilmMakerDbContext` unless a repository is explicitly introduced for a justified reason.

### Storage Abstractions

Files:

- `IAssetFileStorage.cs`

Purpose:

- Allows Application use cases to save uploaded asset files without depending on ASP.NET Core `IFormFile` or local filesystem APIs.

Current use:

- Production Company profile creation accepts an optional logo upload.
- Service Provider profile creation/update accepts an optional profile image upload.
- The API controller converts `IFormFile` to Application `AssetFile`.
- The Application use case saves the file through `IAssetFileStorage`.
- The saved relative asset path is stored in `ProductionCompanyProfiles.Logo` or `ServiceProviderProfiles.ProfileImage`.

## Application Layer: `FilmMaker.Application\Common`

Current folder:

- `Settings`

### `JwtSettings`

File:

- `Settings\JwtSettings.cs`

Purpose:

- Strongly typed settings class for JWT configuration.

Properties:

- `Secret`
- `Issuer`
- `Audience`
- `ExpirationMinutes`

Section name:

- `Jwt`

Meaning:

- Infrastructure binds the `Jwt` section from configuration into this class.

## Domain Layer: `FilmMaker.Domain\Models`

Current status:

- 44 model classes exist.
- These models match the physical database tables from the SQL scripts.
- The models are scaffolded-style EF Core entities with scalar properties and navigation properties.
- The classes are declared as `partial`, which allows adding domain behavior in separate files later without modifying scaffolded code directly.

Current model groups:

### User And Profile Models

- `User`
- `AdminProfile`
- `LocationManagerProfile`
- `LocationOwnerProfile`
- `ProductionCompanyProfile`
- `ProductionCompanyProductionType`
- `ServiceProviderProfile`
- `VerificationRequest`

Purpose:

- Represent common user authentication data and role-specific profile data.
- `User` has optional one-to-one navigations to the role profiles.
- `VerificationRequest` links a user to an optional reviewing admin profile.
- `ProductionCompanyProductionType` links Production Companies to their selected Project Types and represents the many-to-many relationship between `ProductionCompanyProfile` and `ProjectType`.

### Lookup And Reference Models

- `Country`
- `City`
- `LocationType`
- `ServiceType`
- `ProjectType`
- `JobTitle`

Purpose:

- Represent shared lookup/reference data used by locations, services, projects, production companies, and itinerary crew members.

### Location Models

- `Location`
- `LocationMedium`
- `LocationManagementAssignment`
- `LocationManagerCity`
- `LocationManagerProject`

Purpose:

- Represent owned locations, location media, manager-location management assignments, manager city coverage, and previous professional projects for Location Managers.

### Project And Assignment Models

- `Project`
- `ProjectLocationManagerAssignment`

Purpose:

- Represent Production Company projects and the assignment of those projects to Location Managers.

Important business meaning:

- `Project` is owned by a Production Company.
- `ProjectLocationManagerAssignment` gives delegated authority to a Location Manager only when accepted and active.

### Booking, Visit, Contract, Payment, And Cancellation Models

- `BookingRequest`
- `VisitRequest`
- `DigitalContract`
- `ContractApproval`
- `Payment`
- `EscrowTransaction`
- `CancellationRequest`

Purpose:

- Represent location booking/visit workflows and downstream contract/payment/cancellation workflows.

Important business meaning:

- `BookingRequest` and `VisitRequest` are separate models.
- `BookingRequest` and `VisitRequest` both track `RequestedByUserId`, `RecipientUserId`, and optional `ProjectAssignmentId`.
- `ProjectAssignmentId` supports delegated Location Manager operations.

### Service Marketplace Models

- `Service`
- `ServiceImage`
- `ServiceRequest`
- `ServiceProviderRequest`
- `ServiceBooking`
- `ServiceProviderCity`

Purpose:

- Represent service provider offerings, service images, production/project service needs, requests sent to providers, final service bookings, and provider city coverage.

Important business meaning:

- `ServiceRequest`, `ServiceProviderRequest`, and `ServiceBooking` are separate workflow steps.

### Itinerary Models

- `Itinerary`
- `ItineraryStop`
- `ItineraryCrewMember`
- `ItineraryDriver`
- `ItineraryVehicle`

Purpose:

- Represent Location Manager itinerary planning, stops, crew members, drivers, and vehicles.

Important business meaning:

- Crew members, drivers, vehicles, and stops are inside the itinerary context.

### Communication And Admin Models

- `Conversation`
- `ConversationParticipant`
- `Message`
- `Notification`
- `ModerationAction`

Purpose:

- Represent conversations, participants, messages, notifications, and admin moderation actions.

## Infrastructure Layer: `FilmMaker.Infrastructure\Authentication`

Current files:

- `JwtTokenGenerator.cs`
- `PasswordHasher.cs`

### `JwtTokenGenerator`

Implements:

- `IJwtGenerator`

Purpose:

- Generates JWT tokens for `User`.

Claims included:

- `JwtRegisteredClaimNames.Sub` with user id
- `JwtRegisteredClaimNames.Email` with user email
- `ClaimTypes.NameIdentifier` with user id
- `ClaimTypes.Role` with user role

Signing:

- Uses `SymmetricSecurityKey`.
- Uses `HmacSha256`.
- Uses values from `JwtSettings`.

Token lifetime:

- Uses `ExpirationMinutes` from `JwtSettings`.

Meaning:

- JWT generation is implemented in Infrastructure and exposed through the Application abstraction.

### `PasswordHasher`

Implements:

- `IPasswordHash`

Purpose:

- Hashes and verifies passwords.

Implementation:

- Uses `Microsoft.AspNetCore.Identity.PasswordHasher<object>`.

Verification:

- Accepts both:
  - `PasswordVerificationResult.Success`
  - `PasswordVerificationResult.SuccessRehashNeeded`

Meaning:

- Password hashing is already abstracted and implemented.

## Infrastructure Layer: `FilmMaker.Infrastructure\Persistence`

Current files:

- `FilmMakerDbContext.cs`
- `Configurations\*.cs`

Current status:

- `FilmMakerDbContext` exists and implements `IFilmMakerDbContext`.
- 44 `DbSet<T>` properties exist.
- 44 EF Core configuration classes exist.
- Configurations are applied automatically through `ApplyConfigurationsFromAssembly`.

### `FilmMakerDbContext`

Purpose:

- EF Core SQL Server context for the Film Maker database.

Key behavior:

- Inherits from `DbContext`.
- Implements `IFilmMakerDbContext`.
- Exposes `DbSet<T>` for all scaffolded models.
- Calls `modelBuilder.ApplyConfigurationsFromAssembly(typeof(FilmMakerDbContext).Assembly)`.

Meaning:

- Entity mappings are separated into configuration classes.
- Application code can work through `IFilmMakerDbContext` while runtime uses `FilmMakerDbContext`.

### EF Core Configurations

Configuration classes exist for all 44 models:

- `AdminProfileConfiguration`
- `BookingRequestConfiguration`
- `CancellationRequestConfiguration`
- `CityConfiguration`
- `ContractApprovalConfiguration`
- `ConversationConfiguration`
- `ConversationParticipantConfiguration`
- `CountryConfiguration`
- `DigitalContractConfiguration`
- `EscrowTransactionConfiguration`
- `ItineraryConfiguration`
- `ItineraryCrewMemberConfiguration`
- `ItineraryDriverConfiguration`
- `ItineraryStopConfiguration`
- `ItineraryVehicleConfiguration`
- `JobTitleConfiguration`
- `LocationConfiguration`
- `LocationManagementAssignmentConfiguration`
- `LocationManagerCityConfiguration`
- `LocationManagerProfileConfiguration`
- `LocationManagerProjectConfiguration`
- `LocationMediumConfiguration`
- `LocationOwnerProfileConfiguration`
- `LocationTypeConfiguration`
- `MessageConfiguration`
- `ModerationActionConfiguration`
- `NotificationConfiguration`
- `PaymentConfiguration`
- `ProductionCompanyProfileConfiguration`
- `ProductionCompanyProductionTypeConfiguration`
- `ProjectConfiguration`
- `ProjectLocationManagerAssignmentConfiguration`
- `ProjectTypeConfiguration`
- `ServiceBookingConfiguration`
- `ServiceConfiguration`
- `ServiceImageConfiguration`
- `ServiceProviderCityConfiguration`
- `ServiceProviderProfileConfiguration`
- `ServiceProviderRequestConfiguration`
- `ServiceRequestConfiguration`
- `ServiceTypeConfiguration`
- `UserConfiguration`
- `VerificationRequestConfiguration`
- `VisitRequestConfiguration`

Common mapping patterns:

- Tables map to schema `FilmMaker`.
- `CreatedAt` commonly defaults to `getdate()`.
- `IsActive` commonly defaults to `true`.
- String lengths are configured according to the database.
- Decimal precision is configured for prices, amounts, ratings, latitude, and longitude where applicable.
- Relationships are configured with `HasOne`, `WithMany` or `WithOne`, `HasForeignKey`, and database constraint names.
- Most required relationships use `DeleteBehavior.ClientSetNull`, which avoids database cascade behavior from EF for required relationships.

Important mapped examples:

- `User.Email` has unique index `UQ_Users_Email`.
- `User` has one-to-one profile navigations for Admin, Location Manager, Location Owner, Production Company, and Service Provider.
- `Location` maps to `City`, `LocationOwnerProfile`, and `LocationType`.
- `BookingRequest` maps to `Project`, `ProductionCompanyProfile`, `Location`, requested user, recipient user, and optional project assignment.
- `VisitRequest` maps similarly to `BookingRequest`.
- `ServiceRequest` maps to `Project`, `ProductionCompanyProfile`, `Location`, `ServiceType`, requested user, optional project assignment, and optional assigned Location Manager.
- `ProjectLocationManagerAssignment` maps to `Project`, `LocationManagerProfile`, and assigning `ProductionCompanyProfile`.
- `ProductionCompanyProductionType` maps `ProductionCompanyProfile` to `ProjectType` and represents their many-to-many relationship.

## Infrastructure Dependency Injection

File:

- `FilmMaker.Infrastructure\DependencyInjection.cs`

Purpose:

- Registers Infrastructure services into the API dependency injection container.

Registered services:

- `FilmMakerDbContext` using SQL Server and `DefaultConnection`.
- `IFilmMakerDbContext` resolved from `FilmMakerDbContext`.
- `JwtSettings` bound from the `Jwt` configuration section.
- `IPasswordHash` mapped to `PasswordHasher`.
- `IJwtGenerator` mapped to `JwtTokenGenerator`.
- JWT Bearer authentication.
- Authorization.

JWT validation configuration:

- Validates issuer.
- Validates audience.
- Validates issuer signing key.
- Validates token lifetime.
- Uses `ClockSkew = TimeSpan.Zero`.

Meaning:

- JWT authentication is already wired into the Infrastructure layer.
- Consumers can use `[Authorize]` once business controllers are added.

## API Startup Configuration

File:

- `FilmMaker\Program.cs`

Current setup:

- Adds controllers.
- Calls `AddInfrastructure(builder.Configuration)`.
- Adds Swagger/OpenAPI.
- Configures Swagger Bearer security definition.
- Enables Swagger in Development.
- Uses HTTPS redirection.
- Enables static file serving through `UseStaticFiles()` so saved assets under `wwwroot` can be served.
- Calls `UseAuthentication()`.
- Calls `UseAuthorization()`.
- Maps controllers.

Meaning:

- The API host is prepared for JWT-protected endpoints.
- Swagger is prepared to accept Bearer tokens.

## Configuration Files

File:

- `FilmMaker\appsettings.json`

Current settings:

- `ConnectionStrings:DefaultConnection` points to SQL Server database `FilmMakerDb_Dev`.
- `Jwt` section contains:
  - `Secret`
  - `Issuer`
  - `Audience`
  - `ExpirationMinutes`

File:

- `FilmMaker\appsettings.Development.json`

Current settings:

- Development logging configuration.

## What This Means For API Building

The project is not starting from zero.

Already available:

- Database entities.
- EF Core mappings.
- DbContext abstraction.
- SQL Server DbContext implementation.
- JWT token generation.
- JWT authentication registration.
- Password hashing.
- Swagger JWT support.
- A database connection test controller.

Still needed for business API implementation:

- Business controllers or endpoints for the workflow phases.
- Request and response DTOs.
- Application use cases/services.
- Authorization checks based on role and ownership.
- Current user service implementation if use cases need user id/role without reading claims in controllers.
- Validation logic for statuses, ownership, accepted assignments, dates, and workflow transitions.
- Tests.

## Practical Rule For Future AI Work

Before implementing any API, the AI must understand that:

- EF Core scaffolding already exists.
- Domain models should not be recreated.
- `FilmMakerDbContext` and `IFilmMakerDbContext` should be reused.
- JWT infrastructure already exists.
- Password hashing infrastructure already exists.
- New work should focus on business workflow APIs, DTOs, validation, authorization, and use cases.

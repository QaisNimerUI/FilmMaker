# Infrastructure Persistence

This folder contains the EF Core SQL Server persistence implementation for the Film Maker database.

## Current Files And Folders

- `FilmMakerDbContext.cs`
- `Configurations`

## `FilmMakerDbContext.cs`

Class:

- `FilmMakerDbContext`

Inherits:

- `DbContext`

Implements:

- `IFilmMakerDbContext`

Purpose:

- Provides the concrete EF Core database context used at runtime.
- Connects the Application layer abstraction to SQL Server persistence.

Current behavior:

- Exposes `DbSet<T>` properties for all scaffolded Film Maker database models.
- Applies all entity configurations from the Infrastructure assembly using:
  - `modelBuilder.ApplyConfigurationsFromAssembly(typeof(FilmMakerDbContext).Assembly)`

Meaning:

- Application use cases can depend on `IFilmMakerDbContext`.
- Runtime dependency injection resolves that abstraction to this concrete `FilmMakerDbContext`.

## DbSets

The context exposes DbSets for:

- `AdminProfiles`
- `BookingRequests`
- `CancellationRequests`
- `Cities`
- `ContractApprovals`
- `Conversations`
- `ConversationParticipants`
- `Countries`
- `DigitalContracts`
- `EscrowTransactions`
- `Itineraries`
- `ItineraryCrewMembers`
- `ItineraryDrivers`
- `ItineraryStops`
- `ItineraryVehicles`
- `JobTitles`
- `Locations`
- `LocationManagementAssignments`
- `LocationManagerCities`
- `LocationManagerProfiles`
- `LocationManagerProjects`
- `LocationMedia`
- `LocationOwnerProfiles`
- `LocationTypes`
- `Messages`
- `ModerationActions`
- `Notifications`
- `Payments`
- `ProductionCompanyProfiles`
- `ProductionCompanyProductionTypes`
- `Projects`
- `ProjectLocationManagerAssignments`
- `ProjectTypes`
- `Services`
- `ServiceBookings`
- `ServiceImages`
- `ServiceProviderCities`
- `ServiceProviderProfiles`
- `ServiceProviderRequests`
- `ServiceRequests`
- `ServiceTypes`
- `Users`
- `VerificationRequests`
- `VisitRequests`

## `Configurations`

This folder contains 44 EF Core configuration classes.

Each configuration class maps one domain model to the SQL Server database schema.

Current configuration classes:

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

## Common Mapping Patterns

The configuration classes currently handle:

- Mapping tables to schema `FilmMaker`.
- Column max lengths.
- Decimal precision.
- Default values such as `getdate()` for `CreatedAt`.
- Default values such as `true` for `IsActive`.
- Unique indexes where defined by the database.
- Foreign key relationships.
- Constraint names matching the database.
- Delete behavior configuration.

## Important Examples

### User Mapping

`UserConfiguration` maps:

- Table: `FilmMaker.Users`
- Unique index: `UQ_Users_Email`
- Max lengths for email, password, phone number, and role.

### Location Mapping

`LocationConfiguration` maps:

- Table: `FilmMaker.Locations`
- Decimal columns for latitude, longitude, daily price, and hourly price.
- Relationships to:
  - `City`
  - `LocationOwnerProfile`
  - `LocationType`

### Booking Request Mapping

`BookingRequestConfiguration` maps:

- Table: `FilmMaker.BookingRequests`
- Status length.
- Relationships to:
  - `Location`
  - `ProductionCompanyProfile`
  - `ProjectLocationManagerAssignment`
  - `Project`
  - recipient `User`
  - requested-by `User`

### Visit Request Mapping

`VisitRequestConfiguration` maps:

- Table: `FilmMaker.VisitRequests`
- Status length.
- Relationships to:
  - `Location`
  - `ProductionCompanyProfile`
  - `ProjectLocationManagerAssignment`
  - `Project`
  - recipient `User`
  - requested-by `User`

### Service Request Mapping

`ServiceRequestConfiguration` maps:

- Table: `FilmMaker.ServiceRequests`
- Relationships to:
  - assigned `LocationManagerProfile`
  - `Location`
  - `ProductionCompanyProfile`
  - `ProjectLocationManagerAssignment`
  - `Project`
  - requested-by `User`
  - `ServiceType`

### Project Assignment Mapping

`ProjectLocationManagerAssignmentConfiguration` maps:

- Table: `FilmMaker.ProjectLocationManagerAssignments`
- Status length.
- Relationships to:
  - assigning `ProductionCompanyProfile`
  - `LocationManagerProfile`
  - `Project`

### Production Company Production Type Mapping

`ProductionCompanyProductionTypeConfiguration` maps:

- Table: `FilmMaker.ProductionCompanyProductionTypes`
- Unique index on:
  - `ProductionCompanyId`
  - `ProjectTypeId`
- Relationships to:
  - `ProductionCompanyProfile`
  - `ProjectType`

This table represents the many-to-many relationship between Production Companies and selected production/project types.

## Related Dependency Injection

Persistence is registered in:

- `FilmMaker.Infrastructure\DependencyInjection.cs`

Current registration:

- Reads `ConnectionStrings:DefaultConnection`.
- Registers `FilmMakerDbContext` using SQL Server.
- Registers `IFilmMakerDbContext` by resolving the scoped `FilmMakerDbContext`.

## Current Status

This folder is already scaffolded and wired for EF Core SQL Server persistence.

Future business APIs should:

- Reuse `IFilmMakerDbContext`.
- Reuse existing DbSets and model configurations.
- Avoid recreating entity mappings.
- Add business validation in Application/API logic, not inside EF configurations unless it is a database mapping concern.

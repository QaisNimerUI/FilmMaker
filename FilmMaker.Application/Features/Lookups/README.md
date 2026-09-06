# Lookup Use Cases

This folder contains Application-layer use cases for the foundation lookup APIs (Phase 1).

Controllers under `FilmMaker\Controllers\Lookups` must stay thin: HTTP routing, authorization
attributes, calling one use case, and mapping `ApplicationResult<T>` to an HTTP response.

## Lookups

| Lookup | Folder | Route | Fields |
|--------|--------|-------|--------|
| Countries | `Countries` | `api/lookups/countries` | `Name` |
| Cities | `Cities` | `api/lookups/cities` | `CountryId`, `Name` |
| LocationTypes | `LocationTypes` | `api/lookups/location-types` | `Name`, `Description?` |
| ServiceTypes | `ServiceTypes` | `api/lookups/service-types` | `Name`, `Description?` |
| ProjectTypes | `ProjectTypes` | `api/lookups/project-types` | `Name`, `Description?` |
| JobTitles | `JobTitles` | `api/lookups/job-titles` | `Name`, `Description?` |

Each lookup has the same five use cases:

- `GetAll\Get<X>UseCase.cs` - active rows only, ordered by name, `AsNoTracking` projection,
  returns `IReadOnlyList<<X>Response>` directly (no failure path).
- `GetById\Get<X>ByIdUseCase.cs` - active row by id, returns `<X>Response?`.
- `Create\Create<X>UseCase.cs` - validates input, rejects a duplicate active name, inserts,
  returns `ApplicationResult<<X>Response>`.
- `Update\Update<X>UseCase.cs` - **partial update**. `Update<X>Request` fields are all nullable; a
  field left out (or `null`) keeps its current value, only present fields change. Validates the
  present fields, loads the active row (`NotFound` otherwise), rejects a duplicate active name on
  another row when the name is changing, sets `UpdatedAt`. For description-carrying lookups, send
  `description: ""` to clear it.
- `Deactivate\Deactivate<X>UseCase.cs` - loads the active row (`NotFound` - "was not found or is
  already inactive" - otherwise), sets `IsActive = false` and `UpdatedAt`, and returns a
  `LookupDeactivatedResponse` (`Message`, `Id`, `IsActive`). Delete is always a deactivation, never a
  physical delete, because lookups may be referenced by business records. The controller returns
  `200 OK` with that body (not `204`), so every write returns a `message`.

## Shared Files

Path: `Common\`

- `LookupValidation.cs`
  - `Name(name, lookupLabel)` - required, max `NameMaxLength` (100).
  - `Description(description)` - optional, max `DescriptionMaxLength` (500).
  - `NormalizeDescription(description)` - trims, returns `null` when blank.
  - Limits mirror the database column sizes.
- `LookupDeactivatedResponse.cs` - `Message`, `Id`, `IsActive`; returned by every lookup `DELETE`.

All six lookups use both.

## Rules

- Read endpoints (`GET`) allow anonymous access - lookups can be needed before login/signup.
- Write endpoints (`POST`, `PUT`, `DELETE`) require the `Admin` role.
- Names are unique among active rows (case-insensitive at the database level). Cities are unique
  per country. This is enforced in the use cases as a `Conflict`; no unique index is defined yet
  (schema change, deferred to the hardening pass).
- `Cities` create validates that `CountryId` references an active `Country`; `Cities` update
  validates it only when `countryId` is present in the body.
- `GET api/lookups/cities` accepts an optional `?countryId=` query parameter.
- `PUT` on every lookup is a partial update - see the Update use case note above.

## Architecture Rule

Lookup business/input logic lives here, not in the controllers. Controllers must not query EF
Core, create entities, run business checks, or call `SaveChangesAsync`. No Repository Pattern,
Unit of Work, or MediatR is used.

The four simple lookups (LocationTypes, ServiceTypes, ProjectTypes, JobTitles) are deliberately
kept as explicit per-lookup classes - matching the Countries pattern - rather than a shared
generic base, so every lookup reads the same way.

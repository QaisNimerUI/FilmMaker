# API Development Progress

This file tracks API implementation progress by phase and part.

## Phase 1: Foundation Lookup APIs

Status:

- Completed

### Part 1: Countries

Status:

- Completed
- Refactored to thin controller
- Build passing

Implemented file:

- `FilmMaker\Controllers\Lookups\CountriesController.cs`
- `FilmMaker.Application\Features\Lookups\Countries\GetAll\GetCountriesUseCase.cs`
- `FilmMaker.Application\Features\Lookups\Countries\GetById\GetCountryByIdUseCase.cs`
- `FilmMaker.Application\Features\Lookups\Countries\Create\CreateCountryUseCase.cs`
- `FilmMaker.Application\Features\Lookups\Countries\Update\UpdateCountryUseCase.cs`
- `FilmMaker.Application\Features\Lookups\Countries\Deactivate\DeactivateCountryUseCase.cs`
- `FilmMaker.Application\Features\Lookups\Countries\Common\CountryResponse.cs`

Implemented endpoints:

- `GET api/lookups/countries`
- `GET api/lookups/countries/{id}`
- `POST api/lookups/countries`
- `PUT api/lookups/countries/{id}`
- `DELETE api/lookups/countries/{id}`

Behavior:

- `CountriesController` is a thin controller.
- Country lookup business/input logic lives in Application use cases.
- The API layer maps Application results to HTTP responses.
- Read endpoints return active countries only.
- Read endpoints allow anonymous access because lookups can be needed before login/signup.
- Create, update, and deactivate endpoints require `Admin` role through JWT authorization.
- Delete operation is implemented as deactivation through `IsActive = false`, not physical delete.
  `DELETE` returns `200 OK` with a `LookupDeactivatedResponse` body (`message`, `id`, `isActive`),
  not `204 No Content`, so every lookup write returns a `message`.
- Country name is validated as required and limited to 100 characters according to the database configuration.
- Create and update reject a duplicate active country name (`Conflict`). Comparison relies on the
  default case-insensitive SQL Server collation; no unique index was added (schema change,
  deferred to the security/hardening pass).
- Input validation now uses the shared `FilmMaker.Application\Features\Lookups\Common\LookupValidation.cs`
  helper; the per-feature `CountryValidation.cs` was removed.

Architecture note:

- The original implementation placed EF queries, validation, entity creation, and `SaveChangesAsync` inside `CountriesController`.
- This was corrected by moving that logic into `FilmMaker.Application\Features\Lookups\Countries`.
- No Repository Pattern, Unit of Work, or MediatR was introduced.

Verification:

- Compile verification passed using an alternate output path:
  - `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  - Result: 0 warnings and 0 errors.

### Shared lookup files

- `FilmMaker.Application\Features\Lookups\Common\LookupValidation.cs`
  Shared input validation for all lookup features: `Name(name, label)` (required, max 100),
  `Description(description)` (optional, max 500), and `NormalizeDescription(description)`
  (trim / null-if-blank). Limits mirror the database column sizes.
- `FilmMaker.Application\Features\Lookups\Common\LookupDeactivatedResponse.cs`
  Response record for every lookup `DELETE`: `Message`, `Id`, `IsActive`. Deactivate use cases
  return `ApplicationResult<LookupDeactivatedResponse>`; controllers return `200 OK` with this body
  instead of `204 No Content`.
- `Countries`, `Cities`, `LocationTypes`, `ServiceTypes`, `ProjectTypes`, and `JobTitles` all use both.
- Each lookup controller maps results through a single generic `ToActionResult<T>` helper (the
  earlier per-type `To<X>ActionResult` helpers were removed).
- Deactivate `NotFound` message is "&lt;lookup&gt; was not found or is already inactive." (the row may
  exist but be inactive).
- **`PUT` is a partial update.** The `Update<X>Request` fields are all nullable. A field left out of
  the request body (or sent as `null`) keeps its current value; only fields that are present are
  changed. For the description-carrying lookups, send `description` as `""` to clear it. Name, when
  present, must still be non-empty and unique among active rows.

### Part 2: Cities

Status:

- Completed
- Build passing with alternate output path

Implemented files:

- `FilmMaker\Controllers\Lookups\CitiesController.cs`
- `FilmMaker.Application\Features\Lookups\Cities\GetAll\GetCitiesUseCase.cs`
- `FilmMaker.Application\Features\Lookups\Cities\GetById\GetCityByIdUseCase.cs`
- `FilmMaker.Application\Features\Lookups\Cities\Create\CreateCityUseCase.cs`
- `FilmMaker.Application\Features\Lookups\Cities\Update\UpdateCityUseCase.cs`
- `FilmMaker.Application\Features\Lookups\Cities\Deactivate\DeactivateCityUseCase.cs`
- `FilmMaker.Application\Features\Lookups\Cities\Common\CityResponse.cs`

Implemented endpoints:

- `GET api/lookups/cities` (optional `?countryId=` filter)
- `GET api/lookups/cities/{id}`
- `POST api/lookups/cities`
- `PUT api/lookups/cities/{id}`
- `DELETE api/lookups/cities/{id}`

Behavior:

- Thin controller; all logic in Application use cases; `ApplicationResult<T>` mapped to HTTP.
- Read endpoints return active cities only and allow anonymous access.
- `GET api/lookups/cities?countryId=<id>` filters by country; without the parameter all active
  cities are returned, ordered by country name then city name.
- Responses include `CountryId` and `CountryName`.
- Create and update validate that `CountryId` references an active `Country` (`Validation` error otherwise).
- Create and update reject a duplicate active city name within the same country (`Conflict`).
- Create, update, and deactivate require the `Admin` role.
- Delete is deactivation through `IsActive = false`, not physical delete.
- City name is required and limited to 100 characters (database column size).

### Part 3: LocationTypes

Status:

- Completed
- Build passing with alternate output path

Implemented files:

- `FilmMaker\Controllers\Lookups\LocationTypesController.cs`
- `FilmMaker.Application\Features\Lookups\LocationTypes\GetAll\GetLocationTypesUseCase.cs`
- `FilmMaker.Application\Features\Lookups\LocationTypes\GetById\GetLocationTypeByIdUseCase.cs`
- `FilmMaker.Application\Features\Lookups\LocationTypes\Create\CreateLocationTypeUseCase.cs`
- `FilmMaker.Application\Features\Lookups\LocationTypes\Update\UpdateLocationTypeUseCase.cs`
- `FilmMaker.Application\Features\Lookups\LocationTypes\Deactivate\DeactivateLocationTypeUseCase.cs`
- `FilmMaker.Application\Features\Lookups\LocationTypes\Common\LocationTypeResponse.cs`

Implemented endpoints:

- `GET api/lookups/location-types`
- `GET api/lookups/location-types/{id}`
- `POST api/lookups/location-types`
- `PUT api/lookups/location-types/{id}`
- `DELETE api/lookups/location-types/{id}`

Behavior:

- Thin controller; all logic in Application use cases; `ApplicationResult<T>` mapped to HTTP.
- Read endpoints return active rows only and allow anonymous access.
- `Name` (required, max 100) and optional `Description` (max 500); description is trimmed and
  stored as `null` when blank.
- Create and update reject a duplicate active name (`Conflict`).
- Create, update, and deactivate require the `Admin` role.
- Delete is deactivation through `IsActive = false`.

### Part 4: ServiceTypes

Status:

- Completed
- Build passing with alternate output path

Implemented files:

- `FilmMaker\Controllers\Lookups\ServiceTypesController.cs`
- `FilmMaker.Application\Features\Lookups\ServiceTypes\GetAll\GetServiceTypesUseCase.cs`
- `FilmMaker.Application\Features\Lookups\ServiceTypes\GetById\GetServiceTypeByIdUseCase.cs`
- `FilmMaker.Application\Features\Lookups\ServiceTypes\Create\CreateServiceTypeUseCase.cs`
- `FilmMaker.Application\Features\Lookups\ServiceTypes\Update\UpdateServiceTypeUseCase.cs`
- `FilmMaker.Application\Features\Lookups\ServiceTypes\Deactivate\DeactivateServiceTypeUseCase.cs`
- `FilmMaker.Application\Features\Lookups\ServiceTypes\Common\ServiceTypeResponse.cs`

Implemented endpoints:

- `GET api/lookups/service-types`
- `GET api/lookups/service-types/{id}`
- `POST api/lookups/service-types`
- `PUT api/lookups/service-types/{id}`
- `DELETE api/lookups/service-types/{id}`

Behavior:

- Same shape and rules as LocationTypes (`Name` required max 100, optional `Description` max 500,
  duplicate active name rejected, admin-only writes, delete = deactivate).

### Part 5: ProjectTypes

Status:

- Completed
- Build passing with alternate output path

Implemented files:

- `FilmMaker\Controllers\Lookups\ProjectTypesController.cs`
- `FilmMaker.Application\Features\Lookups\ProjectTypes\GetAll\GetProjectTypesUseCase.cs`
- `FilmMaker.Application\Features\Lookups\ProjectTypes\GetById\GetProjectTypeByIdUseCase.cs`
- `FilmMaker.Application\Features\Lookups\ProjectTypes\Create\CreateProjectTypeUseCase.cs`
- `FilmMaker.Application\Features\Lookups\ProjectTypes\Update\UpdateProjectTypeUseCase.cs`
- `FilmMaker.Application\Features\Lookups\ProjectTypes\Deactivate\DeactivateProjectTypeUseCase.cs`
- `FilmMaker.Application\Features\Lookups\ProjectTypes\Common\ProjectTypeResponse.cs`

Implemented endpoints:

- `GET api/lookups/project-types`
- `GET api/lookups/project-types/{id}`
- `POST api/lookups/project-types`
- `PUT api/lookups/project-types/{id}`
- `DELETE api/lookups/project-types/{id}`

Behavior:

- Same shape and rules as LocationTypes.
- `ProjectType` is also referenced as the Production Company "production type" through
  `ProductionCompanyProductionTypes`; this feature manages the lookup rows only.

### Part 6: JobTitles

Status:

- Completed
- Build passing with alternate output path

Implemented files:

- `FilmMaker\Controllers\Lookups\JobTitlesController.cs`
- `FilmMaker.Application\Features\Lookups\JobTitles\GetAll\GetJobTitlesUseCase.cs`
- `FilmMaker.Application\Features\Lookups\JobTitles\GetById\GetJobTitleByIdUseCase.cs`
- `FilmMaker.Application\Features\Lookups\JobTitles\Create\CreateJobTitleUseCase.cs`
- `FilmMaker.Application\Features\Lookups\JobTitles\Update\UpdateJobTitleUseCase.cs`
- `FilmMaker.Application\Features\Lookups\JobTitles\Deactivate\DeactivateJobTitleUseCase.cs`
- `FilmMaker.Application\Features\Lookups\JobTitles\Common\JobTitleResponse.cs`

Implemented endpoints:

- `GET api/lookups/job-titles`
- `GET api/lookups/job-titles/{id}`
- `POST api/lookups/job-titles`
- `PUT api/lookups/job-titles/{id}`
- `DELETE api/lookups/job-titles/{id}`

Behavior:

- Same shape and rules as LocationTypes.
- Used by itinerary crew members (`ItineraryCrewMember.JobTitleId`).

### Dependency injection

- `Program.cs` no longer registers use cases one by one. Every concrete Application class whose
  name ends with `UseCase` is registered as scoped by an assembly scan. Adding a new use case
  only requires creating the class.

Architecture note (Parts 2-6):

- Every lookup follows the Countries pattern: five explicit use cases (GetAll / GetById / Create /
  Update / Deactivate) + a thin controller + a `Common` response record. The four simple lookups
  (LocationTypes, ServiceTypes, ProjectTypes, JobTitles) are intentionally kept as explicit
  per-lookup classes for consistency with the existing code rather than a shared generic base.
- No Repository Pattern, Unit of Work, or MediatR was introduced.

Verification (Phase 1 Parts 2-6):

- Compile verification passed using an alternate output path:
  - `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  - Result: 0 warnings and 0 errors.

Phase 1 result:

- Foundation lookup APIs are completed for Countries, Cities, LocationTypes, ServiceTypes,
  ProjectTypes, and JobTitles.
- Cities lookup rows are available for Phase 3 (Location creation validates `CityId` and
  `LocationTypeId`).

Next recommended phase:

- Phase 3: Location Owner Workflow.

## Phase 2: Identity, Roles, Profiles, And Verification

Status:

- Started

### Part 1: Auth Core

Status:

- Completed
- Refactored to thin controller
- Build passing

Implemented files:

- `FilmMaker\Controllers\Auth\AuthController.cs`
- `FilmMaker.Application\Common\Security\UserRoles.cs`
- `FilmMaker.Application\Features\Auth\Signup\SignupUseCase.cs`
- `FilmMaker.Application\Features\Auth\Login\LoginUseCase.cs`
- `FilmMaker.Application\Features\Auth\Common\AuthResponse.cs`
- `FilmMaker.Application\Features\Auth\Common\AuthValidation.cs`

Updated files:

- `FilmMaker\Controllers\Lookups\CountriesController.cs`
- `FilmMaker\Program.cs`

Implemented endpoints:

- `POST api/auth/signup`
- `POST api/auth/login`

Behavior:

- `AuthController` is a thin controller.
- Signup and login business/application logic now lives in Application use cases.
- The API layer maps `ApplicationResult<T>` to HTTP responses.
- Signup creates a `Users` record.
- Signup hashes the password through `IPasswordHash`.
- Signup stores the selected role in `Users.Role`.
- Signup returns a JWT generated through `IJwtGenerator`.
- Login validates the email and password.
- Login returns a JWT generated through `IJwtGenerator`.
- Signup allows public registration for:
  - `LocationManager`
  - `LocationOwner`
  - `ProductionCompany`
  - `ServiceProvider`
- Public `Admin` signup is not enabled because Admin registration is not defined in the provided project documents.
- User email is normalized to lowercase before storage and lookup.
- Duplicate email registration is rejected.
- Inactive users cannot login.

Architecture note:

- The original implementation placed validation, EF queries, password hashing, user creation, `SaveChangesAsync`, and JWT generation inside `AuthController`.
- This was corrected by moving that logic into `FilmMaker.Application\Features\Auth`.
- No Repository Pattern, Unit of Work, or MediatR was introduced.

Verification:

- Compile verification passed using an alternate output path:
  - `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\User\source\repos\FilmMaker\.build-check\`
  - Result: 0 warnings and 0 errors.

Next recommended part:

- Phase 2 Part 2: Current User.

### Part 2: Current User

Status:

- Completed
- Build passing with alternate output path

Implemented files:

- `FilmMaker.Infrastructure\Authentication\CurrentUserService.cs`
- `FilmMaker.Application\Features\Auth\CurrentUser\GetCurrentUserUseCase.cs`
- `FilmMaker.Application\Features\Auth\Common\CurrentUserResponse.cs`

Updated files:

- `FilmMaker.Infrastructure\DependencyInjection.cs`
- `FilmMaker\Controllers\Auth\AuthController.cs`
- `FilmMaker.Infrastructure\Authentication\README.md`
- `FilmMaker.Application\Abstractions\README.md`

Implemented endpoint:

- `GET api/auth/current-user`

Behavior:

- `CurrentUserService` implements `ICurrentUserService`.
- Reads `UserId` from `ClaimTypes.NameIdentifier`.
- Reads `Role` from `ClaimTypes.Role`.
- Reads `IsAuthenticated` from the authenticated HTTP user identity.
- Registers `IHttpContextAccessor`.
- Registers `ICurrentUserService` as `CurrentUserService`.
- Adds a protected endpoint to verify that JWT claims are readable from the current request.

Verification:

- Normal `dotnet build FilmMaker.sln` was blocked because `FilmMaker.API` was already running and locking DLL files in `bin\Debug\net8.0`.
- Compile verification passed using an alternate output path:
  - `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\User\source\repos\FilmMaker\.build-check\`
  - Result: 0 warnings and 0 errors.

Next recommended part:

- Phase 2 Part 3: Role Profile Creation.

### Part 3: Role Profile Creation

Status:

- Completed
- Build passing with alternate output path

Implemented file:

- `FilmMaker\Controllers\Profiles\ProfilesController.cs`
- `FilmMaker.Application\Features\Profiles\Admin\Create\CreateAdminProfileUseCase.cs`
- `FilmMaker.Application\Features\Profiles\LocationManagers\Create\CreateLocationManagerProfileUseCase.cs`
- `FilmMaker.Application\Features\Profiles\LocationOwners\Create\CreateLocationOwnerProfileUseCase.cs`
- `FilmMaker.Application\Features\Profiles\ProductionCompanies\Create\CreateProductionCompanyProfileUseCase.cs`
- `FilmMaker.Application\Features\Profiles\ServiceProviders\Create\CreateServiceProviderProfileUseCase.cs`
- `FilmMaker.Application\Features\Profiles\Common\ProfileCreatedResponse.cs`
- `FilmMaker.Application\Features\Profiles\Common\ProfileValidation.cs`
- `FilmMaker.Application\Features\Profiles\Common\CurrentUserProfileGuard.cs`
- `FilmMaker.Application\Common\Results\ApplicationResult.cs`

Implemented endpoints:

- `POST api/profiles/admin`
- `POST api/profiles/location-manager`
- `POST api/profiles/location-owner`
- `POST api/profiles/production-company`
- `POST api/profiles/service-provider`

Behavior:

- `ProfilesController` has been refactored to a thin controller.
- Profile creation success responses include a `message`.
- Profile creation failure responses include a `message` explaining the reason.
- Profile creation business logic now lives in Application feature use cases.
- The API layer maps `ApplicationResult<T>` to HTTP responses.
- Every endpoint requires JWT authentication.
- Every endpoint uses `ICurrentUserService.UserId`; request bodies do not accept `UserId`.
- Each profile endpoint requires the matching role.
- Admin profile creation requires `Admin`.
- Location Manager profile creation requires `LocationManager`.
- Location Owner profile creation requires `LocationOwner`.
- Production Company profile creation requires `ProductionCompany`.
- Service Provider profile creation requires `ServiceProvider`.
- Duplicate profile creation for the same user is rejected.
- Location Manager profile creation validates selected active cities and creates `LocationManagerCities`.
- Service Provider profile creation validates selected active cities and creates `ServiceProviderCities`.
- Service Provider profile creation accepts optional `profileImageFile` through `multipart/form-data`.
- Service Provider profile image upload is saved under `wwwroot/assets/service-providers/profile-images`.
- `ServiceProviderProfiles.ProfileImage` stores the returned relative asset path only.
- Service Provider profile creation validates active `ServiceType`.
- Production Company profile creation uses `ProductionTypeIds`.
- Production Company profile creation validates active country, active city, city-country relationship, and selected active production types.
- Production Company profile creation rejects duplicate production type ids.
- Production Company profile creation accepts optional `logoFile` through `multipart/form-data`.
- Production Company logo upload is saved under `wwwroot/assets/production-companies/logos`.
- `ProductionCompanyProfiles.Logo` stores the returned relative asset path only.
- Production Company profile creation creates related `ProductionCompanyProductionTypes`.
- Required field lengths follow the current EF/database configuration.

Architecture note:

- The original implementation placed EF queries, validation, business checks, entity creation, relationship creation, and `SaveChangesAsync` inside `ProfilesController`.
- This was corrected by moving that logic into `FilmMaker.Application\Features\Profiles`.
- No Repository Pattern, Unit of Work, or MediatR was introduced.

Verification:

- Compile verification passed using an alternate output path:
  - `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\User\source\repos\FilmMaker\.build-check\`
  - Result: 0 warnings and 0 errors.

Latest verification:

- Compile verification passed after adding Production Company logo upload support:
  - `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\User\source\repos\FilmMaker\.build-check\`
  - Result: 0 warnings and 0 errors.

### Part 4: Profile Read/Update

Status:

- Completed
- Build passing with alternate output path

Implemented files:

- `FilmMaker.Application\Features\Profiles\GetMyProfile\GetMyProfileUseCase.cs`
- `FilmMaker.Application\Features\Profiles\Admin\Update\UpdateAdminProfileUseCase.cs`
- `FilmMaker.Application\Features\Profiles\LocationManagers\Update\UpdateLocationManagerProfileUseCase.cs`
- `FilmMaker.Application\Features\Profiles\LocationOwners\Update\UpdateLocationOwnerProfileUseCase.cs`
- `FilmMaker.Application\Features\Profiles\ProductionCompanies\Update\UpdateProductionCompanyProfileUseCase.cs`
- `FilmMaker.Application\Features\Profiles\ServiceProviders\Update\UpdateServiceProviderProfileUseCase.cs`
- `FilmMaker.Application\Features\Profiles\Common\ProfileUpdatedResponse.cs`

Updated files:

- `FilmMaker\Controllers\Profiles\ProfilesController.cs`
- `FilmMaker\Program.cs`
- `FilmMaker.Application\Features\Profiles\README.md`

Implemented endpoints:

- `GET api/profiles/me`
- `PUT api/profiles/admin`
- `PUT api/profiles/location-manager`
- `PUT api/profiles/location-owner`
- `PUT api/profiles/production-company`
- `PUT api/profiles/service-provider`

Behavior:

- `GET api/profiles/me` returns the current user's profile based on `Users.Role`.
- Profile read/update success responses include a `message`.
- Profile read/update failure responses include a `message` explaining the reason.
- Request bodies do not accept `UserId`.
- Update endpoints use JWT current user identity only.
- Every update endpoint requires the matching role.
- Location Manager update returns/syncs selected cities.
- Service Provider update validates service type and syncs selected cities.
- Service Provider update supports optional `profileImageFile` through `multipart/form-data`.
- Service Provider update keeps the old profile image path when no new profile image file is sent.
- Production Company update validates country, city, and selected production types.
- Production Company update supports optional `logoFile` through `multipart/form-data`.
- Production Company update keeps the old logo path when no new logo file is sent.
- Multi-select relationship updates deactivate removed rows and activate/add selected rows instead of physical delete.

Architecture note:

- Profile read/update logic lives in Application use cases.
- `ProfilesController` remains a thin controller.
- No Repository Pattern, Unit of Work, or MediatR was introduced.

Verification:

- Compile verification passed using an alternate output path:
  - `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\User\source\repos\FilmMaker\.build-check\`
  - Result: 0 warnings and 0 errors.

### Part 5: Verification Requests

Status:

- Completed
- Build passing with alternate output path

Implemented files:

- `FilmMaker\Controllers\VerificationRequests\VerificationRequestsController.cs`
- `FilmMaker.Application\Features\VerificationRequests\Submit\SubmitVerificationRequestUseCase.cs`
- `FilmMaker.Application\Features\VerificationRequests\README.md`
- `FilmMaker.Application\Common\Security\VerificationRequestStatuses.cs`

Updated files:

- `FilmMaker.Application\Abstractions\Storage\IAssetFileStorage.cs`
- `FilmMaker\Storage\LocalAssetFileStorage.cs`
- `FilmMaker\Program.cs`
- `FilmMaker.Application\Abstractions\README.md`

Implemented endpoint:

- `POST api/verification-requests/submit`

Behavior:

- Endpoint requires JWT authentication.
- Request body does not accept `UserId`.
- Current user is read from JWT through `ICurrentUserService`.
- Submission uses `multipart/form-data`.
- Required files:
  - `identityDocumentFile`
  - `ibanDocumentFile`
- Accepted file types:
  - PDF
  - JPG
  - PNG
  - WebP
- Max file size is 5 MB per document.
- Identity documents are saved under `wwwroot/assets/verification-requests/identity-documents`.
- IBAN documents are saved under `wwwroot/assets/verification-requests/iban-documents`.
- `VerificationRequests.IdentityDocumentUrl` stores the saved identity document path.
- `VerificationRequests.IbanDocumentUrl` stores the saved IBAN document path.
- New requests start with `Status = Pending`.
- Already verified users cannot submit a new verification request.
- Users with an active pending verification request cannot submit another pending request.
- Admin users cannot submit verification requests because Admin users review them.
- Success and failure responses include a clear `message`.

Architecture note:

- Verification request business logic lives in Application use cases.
- `VerificationRequestsController` is a thin controller.
- No Repository Pattern, Unit of Work, or MediatR was introduced.

Verification:

- Compile verification passed using an alternate output path:
  - `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\User\source\repos\FilmMaker\.build-check\`
  - Result: 0 warnings and 0 errors.

### Part 6: Admin Verification Review

Status:

- Completed
- Build passing with alternate output path

Implemented files:

- `FilmMaker\Controllers\Admin\AdminVerificationRequestsController.cs`
- `FilmMaker.Application\Features\Admin\VerificationRequests\GetPending\GetPendingVerificationRequestsUseCase.cs`
- `FilmMaker.Application\Features\Admin\VerificationRequests\Approve\ApproveVerificationRequestUseCase.cs`
- `FilmMaker.Application\Features\Admin\VerificationRequests\Reject\RejectVerificationRequestUseCase.cs`
- `FilmMaker.Application\Features\Admin\VerificationRequests\Common\AdminVerificationReviewGuard.cs`
- `FilmMaker.Application\Features\Admin\VerificationRequests\Common\PendingVerificationRequestResponse.cs`
- `FilmMaker.Application\Features\Admin\VerificationRequests\Common\VerificationRequestReviewResponse.cs`
- `FilmMaker.Application\Features\Admin\VerificationRequests\README.md`

Updated files:

- `FilmMaker\Program.cs`
- `FilmMaker\README\API's Building Workflow\API Development Progress.md`

Implemented endpoints:

- `GET api/admin/verification-requests/pending`
- `POST api/admin/verification-requests/{id}/approve`
- `POST api/admin/verification-requests/{id}/reject`

Behavior:

- `AdminVerificationRequestsController` is a thin controller.
- Admin verification review business logic lives in Application use cases.
- The API layer maps `ApplicationResult<T>` to HTTP responses.
- Every endpoint requires the `Admin` role through JWT authorization.
- Every use case also re-checks that the current user is an active `Admin` and owns an active `AdminProfile` through `AdminVerificationReviewGuard`.
- Request bodies do not accept `UserId` or admin identity; the reviewing admin is read from JWT through `ICurrentUserService`.
- `GET pending` returns active verification requests with `Status = Pending`, ordered by `SubmittedAt`, including the submitting user's email and role.
- Approve sets `VerificationRequests.Status = Approved`, `ReviewedByAdminId`, `ReviewedAt`, clears `RejectionReason`, and sets `Users.IsVerified = true`.
- Reject requires a non-empty `RejectionReason` (max 1000 characters), sets `VerificationRequests.Status = Rejected`, stores `RejectionReason`, sets `ReviewedByAdminId` and `ReviewedAt`, and does not change `Users.IsVerified`.
- `ReviewedByAdminId` stores the reviewing admin's **UserId**, because the `VerificationRequests -> AdminProfiles` foreign key targets the `AdminProfile.UserId` principal key.
- A verification request that is not `Pending` cannot be approved or rejected again and returns a `Conflict` response.
- A missing or inactive verification request returns a `NotFound` response.
- Success and failure responses include a clear `message`.

Architecture note:

- Admin verification review business logic lives in Application use cases.
- `AdminVerificationRequestsController` is a thin controller.
- The controller class is named `AdminVerificationRequestsController` (not the plain `VerificationRequestsController` suggested in the handoff prompt) to avoid a name clash with `FilmMaker\Controllers\VerificationRequests\VerificationRequestsController.cs` and to keep Swagger tags unambiguous. The route is unchanged: `api/admin/verification-requests`.
- No Repository Pattern, Unit of Work, or MediatR was introduced.

Verification:

- Compile verification passed using an alternate output path:
  - `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  - Result: 0 warnings and 0 errors.

Phase 2 result:

- Identity, roles, profiles, and verification APIs are completed.

## Phase 3: Location Owner Workflow

Status:

- Parts 1-4 + Notifications: Completed, build passing with alternate output path.
- Parts 5-8 (view / accept / reject booking and visit requests on owned locations): deferred to the
  Phase 4 bundle - they cannot be exercised until the Production Company request-creation flow
  exists, so they are built together with it.

### Shared

Implemented files:

- `FilmMaker.Application\Common\Security\BookingRequestStatuses.cs` (`Pending`, `Accepted`,
  `Rejected`, `Completed`, `Cancelled`)
- `FilmMaker.Application\Common\Security\VisitRequestStatuses.cs` (`Pending`, `Accepted`,
  `Rejected`, `Cancelled`)
- `FilmMaker.Application\Common\Security\LocationMediaTypes.cs` (`Image`, `Video`)
- `FilmMaker.Application\Features\LocationOwner\Common\CurrentLocationOwnerGuard.cs`
- `FilmMaker.Application\Features\LocationOwner\Locations\Common\OwnedLocation.cs`
- `FilmMaker.Application\Features\LocationOwner\Locations\Common\LocationProjections.cs`
- `FilmMaker.Application\Features\LocationOwner\Locations\Common\LocationValidation.cs`
- `FilmMaker.Application\Features\LocationOwner\Locations\Common\LocationResponse.cs`,
  `LocationSummaryResponse.cs`, `LocationStateResponse.cs`
- `FilmMaker.Application\Features\LocationOwner\Locations\Media\Common\LocationMediaResponse.cs`,
  `LocationMediaValidation.cs`, `LocationMediaMapping.cs`
- `FilmMaker\Controllers\ApplicationResultActionExtensions.cs` - shared
  `ControllerBase.ToActionResult(ApplicationResult<T>)`. New controllers use it instead of a
  per-controller copy of the switch. The older controllers still carry their own private copy and
  can be migrated in a cleanup pass.

### Part 1: Location Owner Dashboard Counts

- `GET api/location-owner/dashboard/counts`
- `FilmMaker.Application\Features\LocationOwner\Dashboard\*`,
  `FilmMaker\Controllers\LocationOwner\LocationOwnerDashboardController.cs`
- Returns `{ activeLocations, archivedLocations, pendingBookingRequests, pendingVisitRequests }`.
  The two request counts stay 0 until Phase 4.

### Part 2: Create / Update / Archive / Restore Locations

- `POST api/location-owner/locations` (`multipart/form-data`)
- `PUT api/location-owner/locations/{id}` (partial update)
- `POST api/location-owner/locations/{id}/archive`
- `POST api/location-owner/locations/{id}/restore`
- `FilmMaker.Application\Features\LocationOwner\Locations\{Create,Update,Archive,Restore}\*`,
  `FilmMaker\Controllers\LocationOwner\LocationsController.cs`

Behavior:

- Create requires at least one image (JPG/PNG/WebP, <= 5 MB each, <= 30 images). `LocationOwnerId`
  comes from the JWT, never the request body. `LocationTypeId` and `CityId` must be active.
- Update is a partial update: a field left out (or `null`) keeps its current value. An archived
  location cannot be edited (`Conflict`).
- Archive sets `IsActive = false`; Restore sets it back to `true`. Never a physical delete. Both
  return `{ message, id, isActive }`.
- `IsThisLocationPublic` is required in the create form; when omitted it binds to `false` (private),
  which is the safe default.

### Part 3: Get Locations

- `GET api/location-owner/locations?status=active|archived` (default `active`) -> `LocationSummaryResponse`
  list (primary image URL + media count, not the full media list).
- `GET api/location-owner/locations/{id}` -> full `LocationResponse` with active media.
- `GET api/location-owner/locations/by-booking-status?status=booked|pending|rejected` -> locations
  that have a booking request in the matching state (`booked` = `Accepted` or `Completed`). Empty
  until Phase 4.
- `FilmMaker.Application\Features\LocationOwner\Locations\{GetMine,GetById,GetByBookingStatus}\*`

### Part 4: Location Media

Route base: `api/location-owner/locations/{locationId}/media`.

- `POST` (`multipart/form-data`) - add an image or video.
- `GET` - active media, primary first then `displayOrder`.
- `PUT .../{mediaId}` - partial update of `displayOrder` / `isPrimary`.
- `POST .../{mediaId}/set-primary`.
- `DELETE .../{mediaId}` - soft delete; rejected (`Conflict`) if it is the last active image; the
  next remaining item is promoted to primary if the deleted one was primary.
- `FilmMaker.Application\Features\LocationOwner\Locations\Media\{Add,GetForLocation,Update,SetPrimary,Delete}\*`,
  `FilmMaker\Controllers\LocationOwner\LocationMediaController.cs`

### Notifications (shared)

- `GET api/notifications?unreadOnly=false`
- `POST api/notifications/{id}/mark-read`
- `POST api/notifications/mark-all-read`
- `FilmMaker.Application\Features\Notifications\*`, `FilmMaker\Controllers\NotificationsController.cs`
- `[Authorize]` for any authenticated user; each user only sees their own notifications. Built here
  because Location Owner needs it, but shared by every role.

Architecture note:

- Every use case starts with `CurrentLocationOwnerGuard` (or reads the JWT user directly for
  notifications). Controllers are thin. Uploaded files use `IFormFile` -> `AssetFile` ->
  `IAssetFileStorage.SaveLocationMediaAsync` (stored under `wwwroot/assets/locations/media`);
  never base64. Media is retained as soft-deleted rows.
- No Repository Pattern, Unit of Work, or MediatR.

Verification:

- Compile verification passed using an alternate output path:
  - `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  - Result: 0 warnings and 0 errors.

## Phase 4: Production Company Workflow

Built in five chunks (A-E) so each is testable before the next. The deferred Phase 3 Parts 5-8
(Location Owner view / accept / reject of booking and visit requests) are folded into Chunk B, and
the Location Manager side of assignments into Chunk C.

### Shared

- `FilmMaker.Application\Common\Security\ProjectStatuses.cs` (`Draft`, `Active`, `Completed`,
  `Cancelled` - the PDF does not define these; new projects start `Draft`).
- `FilmMaker.Application\Common\Security\ProjectAssignmentStatuses.cs` (`Pending`, `Accepted`,
  `Rejected`, `Cancelled`, `Ended` - from the PDF).
- `FilmMaker.Application\Features\ProductionCompany\Common\CurrentProductionCompanyGuard.cs`.
- `FilmMaker\Program.cs` now registers `JsonStringEnumConverter`, so enum query parameters (for
  example `?status=active`) show and bind as names, not numbers.

### Chunk A: Projects + Dashboard

Status: Completed, build passing with alternate output path.

Endpoints:

- `POST api/production-company/projects` - create (starts `Draft`)
- `PUT api/production-company/projects/{id}` - partial update
- `POST api/production-company/projects/{id}/archive` / `/restore`
- `GET api/production-company/projects?status=active|archived` - my projects (summary list)
- `GET api/production-company/projects/{id}` - detail + activity counts
- `GET api/production-company/dashboard/counts` - `{ bookedSites, visitedSites, pendingBookingSites,
  rejectedBookingSites, projects }` (site counts are 0 until Chunk B)

Implemented files:

- `FilmMaker.Application\Features\ProductionCompany\Projects\{Common,Create,Update,Archive,Restore,GetMine,GetById}\*`
- `FilmMaker.Application\Features\ProductionCompany\Dashboard\*`
- `FilmMaker\Controllers\ProductionCompany\ProductionCompanyProjectsController.cs`
- `FilmMaker\Controllers\ProductionCompany\ProductionCompanyDashboardController.cs`
- `FilmMaker.Application\Features\ProductionCompany\README.md`

Behavior:

- `ProductionCompanyId` comes from the JWT, never the request body. `ProjectTypeId` must be active
  **and** must be one of the company's declared production types
  (`ProductionCompanyProductionTypes`). This link is not spelled out in the PDF - decision:
  strict (`Common\CompanyProjectType.cs`).
- Update is a partial update; an archived project cannot be edited (`Conflict`). `Status`, when
  present, must be a known `ProjectStatuses` value (valid transitions are not enforced yet).
- Archive / Restore toggle `IsActive`; never a physical delete.
- A company only ever sees or changes its own projects.

Verification:

- `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  -> 0 warnings, 0 errors.

### Chunk B: Browse locations + booking / visit requests

Status: Completed, build passing with alternate output path. Folds in the deferred Phase 3
Parts 5-8 (Location Owner side).

Production Company endpoints:

- `GET api/production-company/locations` - active **public** locations only; filters `cityId`,
  `countryId`, `locationTypeId`, `minDailyPrice`, `maxDailyPrice`, `keyword`. Owner contact
  details are never exposed (only the owner display name).
- `GET api/production-company/locations/{id}` - detail + media.
- `POST api/production-company/projects/{projectId}/booking-requests` - direct booking request
  (`Status = Pending`, `ProjectAssignmentId = null`, `RecipientUserId` = the location owner's
  user). Rejects a past / inverted date range and a duplicate pending request for the same
  project + location. Raises a notification to the owner.
- `POST api/production-company/projects/{projectId}/visit-requests` - same, single `RequestedDate`.
- `GET api/production-company/booking-requests?status=` / `.../{id}`; same for `visit-requests`.

Location Owner endpoints (were Phase 3 Parts 5-8):

- `GET api/location-owner/booking-requests?status=` / `.../{id}` - requests on the owner's
  locations.
- `POST api/location-owner/booking-requests/{id}/accept` / `/reject` - one use case + an
  `Accept` / `Reject` enum. The request must be on an owned location and `Pending` (`Conflict`
  otherwise). Sets the status and raises a notification back to the requester. Rejection carries no
  reason (no column).
- Same four endpoints for `visit-requests`.

Shared:

- `FilmMaker.Application\Features\Notifications\Common\NotificationWriter.cs` +
  `NotificationTypes.cs` - queue a `Notification` in the same transaction as its event.
- `FilmMaker.Application\Features\ProductionCompany\Common\{RequestValidation,PublicLocation}.cs`.
- Booking / visit request statuses gained `All` + `IsKnown` for the `?status=` filter.

Implemented files:

- `FilmMaker.Application\Features\ProductionCompany\Locations\{Browse,GetById,Common}\*`
- `FilmMaker.Application\Features\ProductionCompany\{BookingRequests,VisitRequests}\{Common,Create,GetMine,GetById}\*`
- `FilmMaker.Application\Features\LocationOwner\{BookingRequests,VisitRequests}\{Common,GetForMyLocations,GetById,Respond}\*`
- `FilmMaker\Controllers\ProductionCompany\{ProductionCompanyLocationsController,ProductionCompanyBookingRequestsController,ProductionCompanyVisitRequestsController}.cs`
- `FilmMaker\Controllers\LocationOwner\{LocationOwnerBookingRequestsController,LocationOwnerVisitRequestsController}.cs`

Verification:

- `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  -> 0 warnings, 0 errors.

Next chunk:

- Chunk C: browse location managers, assign a project, and the Location Manager side
  (accept / reject).

### Chunk C: Location Manager assignment

Status: Completed, build passing with alternate output path. Pulls the Location Manager
accept / reject flow forward from Phase 5 so an assignment can be exercised end to end.

Rules:

- A project may have only ONE **live** assignment at a time (live = `Pending` or `Accepted`).
  A second assign attempt returns `409 Conflict`; switch managers with `reassign` instead.
- `ProjectLocationManagerAssignments` is a per-row junction (one manager per row, many rows
  per project over time) - there is no manager-id list on the project.
- Only the production company that owns the project can assign / cancel / end / reassign.
- Only a `Pending` assignment can be cancelled; only an `Accepted` one can be ended.
- The Location Manager only ever sees or answers assignments addressed to their own profile.
- Reject carries an optional `rejectionReason` (stored in the `RejectionReason` column).
- No `Iban` or other sensitive manager field is exposed in browse / detail.

Production Company endpoints:

- `GET api/production-company/location-managers` - all **active** managers; optional filters
  `cityId` (covers that city, active link), `minRating`, `minYearsExperience`, `keyword`
  (name / bio). Ordered by rating desc, then name.
- `GET api/production-company/location-managers/{id}` - detail + covered cities.
- `POST api/production-company/projects/{projectId}/assignments` - assign the project to a
  manager (`Status = Pending`, `AssignedAt = now`). Validates project ownership + active,
  manager active, and the one-live-assignment rule. Notifies the manager.
- `GET api/production-company/assignments?status=` / `.../{id}` - the company's assignments.
- `POST api/production-company/assignments/{id}/cancel` - `Pending` -> `Cancelled`, notifies
  the manager.
- `POST api/production-company/assignments/{id}/end` - `Accepted` -> `Ended` + `EndedAt`,
  notifies the manager.
- `POST api/production-company/assignments/{id}/reassign` - closes the current live assignment
  (`Accepted` -> `Ended`, otherwise `Cancelled`), creates a fresh `Pending` row for the new
  manager, and notifies both managers. Body is the same `{ locationManagerId, assignmentMessage? }`
  as assign; the new manager must differ from the current one.

Location Manager endpoints:

- `GET api/location-manager/assignments?status=` / `.../{id}` - assignments addressed to the
  current manager. Detail shows the assigning company name and every timestamp.
- `POST api/location-manager/assignments/{id}/accept` - `Pending` -> `Accepted` + `AcceptedAt`,
  notifies the company.
- `POST api/location-manager/assignments/{id}/reject` - `Pending` -> `Rejected` + `RejectedAt`,
  optional body `{ rejectionReason? }`, notifies the company.

Shared:

- `FilmMaker.Application\Common\Security\ProjectAssignmentStatuses.cs` - `All`, `Live`,
  `IsKnown` for the `?status=` filter and the live-assignment guard.
- `NotificationTypes.cs` gained `ProjectAssignmentCreated / Accepted / Rejected / Cancelled /
  Ended`; `NotificationRelatedEntityTypes.ProjectAssignment`.
- `FilmMaker.Application\Features\LocationManager\Common\CurrentLocationManagerGuard.cs` -
  active-manager guard returning the `LocationManagerProfile` snapshot.
- `FilmMaker.Application\Features\ProductionCompany\ProjectAssignments\Common\OwnedAssignment.cs`
  - tracked load + ownership check (`NotFound` never discloses ownership).

Implemented files:

- `FilmMaker.Application\Features\ProductionCompany\LocationManagers\{Browse,GetById,Common}\*`
- `FilmMaker.Application\Features\ProductionCompany\ProjectAssignments\{Assign,GetMine,GetById,Cancel,End,Reassign,Common}\*`
- `FilmMaker.Application\Features\LocationManager\Assignments\{GetMine,GetById,Respond,Common}\*`
- `FilmMaker\Controllers\ProductionCompany\{ProductionCompanyLocationManagersController,ProductionCompanyAssignmentsController}.cs`
- `FilmMaker\Controllers\LocationManager\LocationManagerAssignmentsController.cs`

Verification:

- `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  -> 0 warnings, 0 errors.

Next chunk:

- Chunk D: create / view / cancel service requests.

### Chunk D: Service requests

Status: Completed, build passing with alternate output path.

Scope decision: only the `ServiceRequest` (the production company's statement of a need -
"project X needs service type Y at location Z"). Choosing a service provider, sending a
`ServiceProviderRequest`, the provider accept / reject, and `ServiceBooking` stay for Phase 8;
so does browsing the service catalogue (`GET /services`). `ServiceRequest` has no `Status`
column - it is a work item, not a state machine; its progress is tracked by the child
`ServiceProviderRequest` / `ServiceBooking` rows built later.

Endpoints:

- `POST api/production-company/projects/{projectId}/service-requests` - body
  `{ locationId, serviceTypeId, requestDetails?, startDate?, endDate? }`. Validates: company owns
  the active project; `serviceTypeId` is an active `ServiceType`; the location is active; the
  location has an **`Accepted` booking request for this project** (`422` otherwise - get the
  booking accepted first); no active duplicate for the same project + location + service type
  (`409`). Dates are optional - when supplied, `endDate >= startDate` and neither in the past.
  Sets `ProjectAssignmentId = null`, `AssignedLocationManagerId = null`,
  `RequestedByUserId` = the JWT user. No notification (no recipient yet).
- `GET api/production-company/service-requests?projectId=` - the company's active service
  requests, newest first, optional `projectId` filter.
- `GET api/production-company/service-requests/{id}` - detail. A missing request and one owned by
  another company both return the same `NotFound`.
- `POST api/production-company/service-requests/{id}/cancel` - soft delete (`IsActive = false`);
  `409` if already cancelled. Returns `{ message, id, isActive }`.

Implemented files:

- `FilmMaker.Application\Features\ProductionCompany\ServiceRequests\{Common,Create,GetMine,GetById,Cancel}\*`
- `FilmMaker\Controllers\ProductionCompany\ProductionCompanyServiceRequestsController.cs`

Verification:

- `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  -> 0 warnings, 0 errors.

Next chunk:

- Chunk E: wire the remaining notification events, then Phase 4 is complete.

## Phase 5: Location Manager Project Assignment Workflow

Status: Completed, build passing with alternate output path.

Most of this phase was pulled forward into Phase 4 Chunk C (the location manager's view of
assignments plus accept / reject). Phase 5 adds only the one missing API group -
"View assigned project details".

Coverage of the workflow doc's Phase 5 API groups:

| API group | Endpoint |
| --- | --- |
| View all project assignments by LocationManagerId | `GET api/location-manager/assignments` (Chunk C) |
| View pending / accepted / rejected project assignments | `GET api/location-manager/assignments?status=Pending\|Accepted\|Rejected` (Chunk C) |
| View project assignment details | `GET api/location-manager/assignments/{id}` (Chunk C) |
| Accept project assignment | `POST api/location-manager/assignments/{id}/accept` (Chunk C) |
| Reject project assignment | `POST api/location-manager/assignments/{id}/reject` (Chunk C) |
| **View assigned project details** | `GET api/location-manager/assignments/{id}/project` (this phase) |

New endpoint:

- `GET api/location-manager/assignments/{assignmentId}/project` - the project behind an assignment
  addressed to the current manager. Works for **any active assignment, `Pending` included** - the
  manager needs to read the project to decide whether to accept; acting on it still needs an
  accepted assignment (enforced in Phase 6). A missing assignment and one addressed to another
  manager both return the same `NotFound`. Returns `AssignedProjectResponse` - the project fields
  plus the production company name and the assignment context (`assignmentId`,
  `assignmentStatus`); no internal activity counts.

Implemented files:

- `FilmMaker.Application\Features\LocationManager\Assignments\Common\AssignedProjectResponse.cs`
- `FilmMaker.Application\Features\LocationManager\Assignments\Common\LocationManagerAssignmentProjections.cs`
  (`ToAssignedProject`)
- `FilmMaker.Application\Features\LocationManager\Assignments\GetProject\GetAssignedProjectUseCase.cs`
- `FilmMaker\Controllers\LocationManager\LocationManagerAssignmentsController.cs` (`GetAssignedProject`)

Verification:

- `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  -> 0 warnings, 0 errors.

## Phase 6: Location Manager Operational Workflow

The largest phase - the location manager doing the field work for a project they have accepted.
Built in small stages, each testable.

Deferred out of this phase (listed in the workflow doc but belongs elsewhere, same calls as
earlier phases):

- The service-provider chain ("view all services", "service details by ServiceId", "accepted /
  pending / rejected services by LM", "select service provider", "send service provider request",
  "service provider request status") -> Phase 8, exactly as for Phase 4. In Phase 6 the manager
  can create a `ServiceRequest`; choosing a provider is Phase 8.
- "View all active locations by LocationManagerId" / "locations available to the Location
  Manager" -> `LocationManagementAssignments` = Phase 7.

Profile ("view / save / update Location Manager profile details") is already covered by Phase 2:
`GET api/profiles/my-personal-profile` returns the full manager profile plus covered cities,
`POST api/profiles/create-location-manager`, `PUT api/profiles/update-location-manager` (the
update syncs covered cities). No new work.

### Stage 1: Browse locations for an assigned project

Status: Completed, build passing with alternate output path.

- `FilmMaker.Application\Features\LocationManager\Common\AcceptedProjectAssignment.cs` - the
  shared authorization gate. `LoadForManagerAsync(context, locationManagerId, projectId, ct)`
  returns `Info(AssignmentId, ProjectId, ProductionCompanyId)` when the manager has an
  `Accepted` + active `ProjectLocationManagerAssignment` for that project, otherwise `Forbidden`
  ("You need an accepted assignment for this project to act on it."). Every "on behalf of the
  project" use case in later stages starts with this; `AssignmentId` is what gets stamped on the
  requests the manager creates.
- `GET api/location-manager/projects/{projectId}/locations` - browse active public locations for
  a project the manager is assigned to. Gated by `AcceptedProjectAssignment`. Filters: `cityId`,
  `countryId`, `locationTypeId`, `minDailyPrice`, `maxDailyPrice`, `minHourlyPrice`,
  `maxHourlyPrice`, `keyword`. Reuses the production-company browse DTO / projection
  (`Features\ProductionCompany\Locations\Common` - `LocationBrowseResponse`,
  `LocationBrowseProjections`); owner contact details stay hidden.
- `GET api/location-manager/locations/{id}` - location detail + media. Requires an active
  location manager (no per-project gate - it is a public detail view).

Implemented files:

- `FilmMaker.Application\Features\LocationManager\Common\AcceptedProjectAssignment.cs`
- `FilmMaker.Application\Features\LocationManager\Locations\{Browse,GetById}\*`
- `FilmMaker\Controllers\LocationManager\LocationManagerLocationsController.cs`

Verification:

- `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  -> 0 warnings, 0 errors.

Next stages:

- Stage 2: create booking / visit / service requests on behalf of the assigned project (+ the
  manager's views of what they created). Mirrors Phase 4 Chunks B / D from the manager side; every
  request stamps `ProjectAssignmentId` and `RequestedByUserId` = the manager's user. The owner
  side already exists from Phase 4 Chunk B.
- Stage 3: itineraries (itinerary + stops + map).
- Stage 4: itinerary crew members / drivers / vehicles + export.

### Stage 2: Requests on behalf of the assigned project

Status: Completed, build passing with alternate output path.

The location manager creates booking / visit / service requests for a project they have accepted,
and views them. Every write starts with `CurrentLocationManagerGuard` then
`AcceptedProjectAssignment.LoadForManagerAsync`; the created row is stamped with
`ProjectAssignmentId` = the assignment id and `RequestedByUserId` = the manager's user
(service requests also stamp `AssignedLocationManagerId` = the manager profile id). Validation,
duplicate rules, and notifications match the production-company versions - the DTOs, projections,
`RequestValidation`, and `PublicLocation` helpers are reused from `Features\ProductionCompany`.

Endpoints (all under `api/location-manager`, `LocationManager` role):

- `POST projects/{projectId}/booking-requests` - body `{ locationId, startDate, endDate, requestDetails? }`.
  Location must be active + public; no pending duplicate for the project + location; dates not in
  the past and `endDate >= startDate`. Notifies the location owner (`BookingRequestCreated`).
- `POST projects/{projectId}/visit-requests` - body `{ locationId, requestedDate, requestDetails? }`.
  Same rules, single date. Notifies the owner (`VisitRequestCreated`).
- `POST projects/{projectId}/service-requests` - body
  `{ locationId, serviceTypeId, requestDetails?, startDate?, endDate? }`. `serviceTypeId` active;
  location active; the location must have an `Accepted` booking request for this project (`422`);
  no active duplicate for project + location + service type (`409`); dates optional. No
  notification (no provider targeted yet - Phase 8).
- `GET projects/{projectId}/booking-requests?status=` / `.../visit-requests?status=` /
  `.../service-requests` - all active requests for a project the manager is assigned to, whoever
  created them (gated by `AcceptedProjectAssignment`). `?status=` validated for booking / visit;
  service requests have no status column.
- `GET booking-requests?status=` / `visit-requests?status=` / `service-requests` - requests the
  manager personally sent (`RequestedByUserId` = current user), across every project.

The owner side (view + accept / reject, notification back to the requester) already exists from
Phase 4 Chunk B and works unchanged - it keys on the location owner, not on who created the
request.

Implemented files:

- `FilmMaker.Application\Features\LocationManager\BookingRequests\{Create,GetForProject,GetMine}\*`
- `FilmMaker.Application\Features\LocationManager\VisitRequests\{Create,GetForProject,GetMine}\*`
- `FilmMaker.Application\Features\LocationManager\ServiceRequests\{Create,GetForProject,GetMine}\*`
- `FilmMaker\Controllers\LocationManager\{LocationManagerBookingRequestsController,LocationManagerVisitRequestsController,LocationManagerServiceRequestsController}.cs`

Verification:

- `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  -> 0 warnings, 0 errors.

Next stages:

- Stage 3: itineraries (itinerary + stops + map).
- Stage 4: itinerary crew members / drivers / vehicles + export.

---

### Phase 6 - Stage 3: Itineraries (itinerary + stops + map)

DONE (2026-09-03, compiles 0/0 via `.build-check`).

The location manager builds a travel/shooting plan for a project they have accepted: an itinerary
with an ordered list of stops. Every write starts with `CurrentLocationManagerGuard`. Creating an
itinerary also runs `AcceptedProjectAssignment.LoadForManagerAsync` - the itinerary is always bound
to a project the manager holds an `Accepted`, active assignment for (decision: no standalone
itineraries). Every by-id operation loads through `OwnedItinerary.LoadTrackedAsync`, so a missing
itinerary and one owned by another manager both return the same `NotFound` (ownership never
disclosed).

Endpoints (all under `api/location-manager`, `LocationManager` role):

- `POST projects/{projectId}/itineraries` - body `{ title, startDate?, endDate? }`. Requires an
  accepted assignment for the project. `title` required (<= 200 chars); `endDate >= startDate` when
  both given. Returns the full itinerary (`ItineraryResponse`, stops included).
- `GET itineraries?projectId=` - every active itinerary owned by the current manager, newest first.
  Optional `projectId` filter. Rows carry a `stopCount`.
- `GET itineraries/{id}` - full detail: itinerary fields + project name + active stops ordered by
  `stopOrder`.
- `PUT itineraries/{id}` - partial update of `title` / `startDate` / `endDate`. A deleted itinerary
  cannot be edited (`409`).
- `DELETE itineraries/{id}` - soft delete (`IsActive = false`); already-deleted -> `409`. Returns
  `{ message, id, isActive }`.
- `GET itineraries/{id}/map` - the data a client needs to plot the itinerary: every active stop
  that has coordinates, ordered by `stopOrder`, plus a `bounds` box (`minLatitude`, `minLongitude`,
  `maxLatitude`, `maxLongitude`) so the map can fit its view. `bounds` is `null` when no stop has
  coordinates. The server renders no map image.

Stops are managed as a sub-resource of the itinerary (`api/location-manager/itineraries`):

- `POST {itineraryId}/stops` - body
  `{ locationId?, externalLocationName?, latitude?, longitude?, visitDate?, arrivalTime?, departureTime?, stopOrder?, notes? }`.
  Exactly one of `locationId` / `externalLocationName` must be set (`422` otherwise). When
  `locationId` is used the location must be active; the stop's coordinates default to the
  location's own when not supplied. `departureTime >= arrivalTime` when both given. `stopOrder`
  omitted -> appended after the current highest active stop.
- `PUT {itineraryId}/stops/{stopId}` - partial update of schedule fields
  (`latitude` / `longitude` / `visitDate` / `arrivalTime` / `departureTime` / `stopOrder` / `notes`).
  The stop's target (internal location vs external name) is fixed at creation - delete and re-add
  to change it.
- `DELETE {itineraryId}/stops/{stopId}` - soft delete of one stop; other stops keep their order.

A stop's displayed name and coordinates fall back to the linked location
(`externalLocationName ?? Location.Name`, `Latitude ?? Location.Latitude`, same for longitude).

Implemented files:

- `FilmMaker.Application\Features\LocationManager\Itineraries\Common\*`
  (`ItineraryResponse`, `ItineraryProjections`, `OwnedItinerary`, `ItineraryValidation`)
- `FilmMaker.Application\Features\LocationManager\Itineraries\{Create,GetMine,GetById,Update,Delete,Map}\*`
- `FilmMaker.Application\Features\LocationManager\Itineraries\Stops\{Add,Update,Delete}\*`
- `FilmMaker\Controllers\LocationManager\{LocationManagerItinerariesController,LocationManagerItineraryStopsController}.cs`

Verification:

- `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  -> 0 warnings, 0 errors.

Next stage:

- Stage 4: itinerary crew members / drivers / vehicles (nested CRUD under the itinerary) + export
  itinerary to PDF (QuestPDF).

---

### Phase 6 - Stage 4: Itinerary crew / drivers / vehicles + PDF export

DONE (2026-09-03, compiles 0/0 via `.build-check`).

Crew members, drivers and vehicles are managed as three independent nested sub-resources of an
itinerary. Every use case runs `CurrentLocationManagerGuard`, then loads the itinerary through
`OwnedItinerary.LoadTrackedAsync` (reads) or `OwnedItinerary.LoadActiveTrackedAsync` (writes -
rejects a deleted itinerary with `409`). A missing / other-manager itinerary always returns the
same `NotFound`.

Endpoints - all under `api/location-manager/itineraries/{itineraryId}`, `LocationManager` role,
each group a full CRUD:

- `crew-members` - `POST` / `GET` / `PUT {crewMemberId}` / `DELETE {crewMemberId}`. Body
  `{ fullName, jobTitleId, phoneNumber?, notes? }`. `fullName` required; `jobTitleId` must be an
  active job title.
- `drivers` - `POST` / `GET` / `PUT {driverId}` / `DELETE {driverId}`. Body
  `{ fullName, phoneNumber?, licenseNumber?, notes? }`. `fullName` required. Deleting a driver
  clears `DriverId` on any vehicle that referenced it (no orphan pointer).
- `vehicles` - `POST` / `GET` / `PUT {vehicleId}` / `DELETE {vehicleId}`. Body
  `{ vehicleType, plateNumber, capacity?, driverId?, notes? }`. `vehicleType` + `plateNumber`
  required; `capacity >= 1` when given; `driverId` (when set) must be an active driver on the same
  itinerary. On update, `driverId: 0` detaches the driver.

Every list endpoint returns active rows ordered by id. Deletes are soft and return
`{ message, id, isActive }`.

PDF export:

- `GET api/location-manager/itineraries/{id}/export` -> `application/pdf` file
  (`itinerary-{id}.pdf`). Only the owning manager, active itinerary only, else the usual
  `NotFound`.
- `ExportItineraryUseCase` (Application) gathers an `ItineraryExportModel` (header + stops + crew +
  drivers + vehicles) and calls `IItineraryPdfGenerator`. The Application layer has no rendering
  dependency.
- `IItineraryPdfGenerator` abstraction: `FilmMaker.Application\Abstractions\Documents\`.
  Implementation `FilmMaker\Documents\ItineraryPdfGenerator.cs` uses **QuestPDF 2024.12.3**
  (`LicenseType.Community`, set in a static ctor). Registered as a singleton in `Program.cs`.
- New package: `QuestPDF` 2024.12.3 on `FilmMaker.API.csproj`.

Implemented files:

- `FilmMaker.Application\Features\LocationManager\Itineraries\CrewMembers\{Common,Add,GetList,Update,Delete}\*`
- `FilmMaker.Application\Features\LocationManager\Itineraries\Drivers\{Common,Add,GetList,Update,Delete}\*`
- `FilmMaker.Application\Features\LocationManager\Itineraries\Vehicles\{Common,Add,GetList,Update,Delete}\*`
- `FilmMaker.Application\Features\LocationManager\Itineraries\Export\{ItineraryExportModel,ExportItineraryUseCase}.cs`
- `FilmMaker.Application\Abstractions\Documents\IItineraryPdfGenerator.cs`
- `FilmMaker\Documents\ItineraryPdfGenerator.cs`
- `FilmMaker\Controllers\LocationManager\{LocationManagerItineraryCrewMembersController,LocationManagerItineraryDriversController,LocationManagerItineraryVehiclesController}.cs`
- `FilmMaker\Controllers\LocationManager\LocationManagerItinerariesController.cs` (+ `export` action)
- `OwnedItinerary.LoadActiveTrackedAsync` added.

Verification:

- `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  -> 0 warnings, 0 errors.

This completes **Phase 6**. Next: Phase 7 (Location Management Assignment Workflow).

#### Stage 4 follow-up: itinerary summary / warnings (2026-09-03, compiles 0/0)

`GET api/location-manager/itineraries/{id}` now also returns a `summary` object (only on the
single-itinerary detail - `null` on create / update):
`{ peopleCount, crewCount, driverCount, vehicleCount, totalVehicleCapacity, hasEnoughCapacity, warnings[] }`.
`peopleCount` = crew + drivers. `warnings` is plain-language strings for logical mismatches:
too few seats, vehicles with no seat count, drivers with no vehicle, stops with no coordinates,
an empty itinerary. Nothing is blocked - purely informational. Same block renders as a "Summary"
section in the exported PDF.

Computed at read time by `ItinerarySummaryLoader` (no DB schema change). Reviewed and kept.

---

## Phase 8: Service Provider Workflow

Phase 7 (Location Management Assignment) was skipped by the product owner (2026-09-03) - it builds
a permission record with no consumer in scope; revisit if a concrete "managing manager does X"
requirement appears. Skipping it has no impact on Phases 8-11.

Phase 8 is built in three stages: A) the provider builds their catalog; B) production companies /
location managers browse the catalog; C) the request -> accept -> booking chain
(`ServiceRequest -> ServiceProviderRequest -> ServiceBooking`, the piece deferred from Phase 4
Chunk D).

### Stage A: Service provider catalog (2026-09-03, compiles 0/0 via `.build-check`)

`api/service-provider`, `ServiceProvider` role. Every use case starts with
`CurrentServiceProviderGuard` (active user + active `ServiceProviderProfile`; its `Id` is what
`Service.ServiceProviderId` stores). By-id operations load through `OwnedService.LoadAsync`, so a
missing service and one owned by another provider return the same `NotFound`.

- `GET dashboard/counts` -> `{ activeServices, pendingRequests, acceptedRequests, bookings }`.
  Requests/bookings counts query the Stage C tables (already present); they read 0 until Stage C.
- Services CRUD under `api/service-provider/services`:
  - `POST` - `{ name, serviceTypeId, description?, startingPrice? }`. `name` required (<=200);
    `startingPrice >= 0`; `serviceTypeId` must be an active service type.
  - `GET` - the provider's active services, newest first, each with an `imageCount`.
  - `GET {id}` - detail with active images ordered by display order.
  - `PUT {id}` - partial update (`name` / `serviceTypeId` / `description` / `startingPrice`). A
    deactivated service cannot be edited (`409`).
  - `DELETE {id}` - deactivate (soft, `IsActive = false`); already deactivated -> `409`.
- Service images under `api/service-provider/services/{serviceId}/images` (multipart, stored under
  `wwwroot/assets/services/images`, path only in the DB - same rule as location media):
  - `POST` - `file` (JPG/PNG/WebP, <=5 MB) + `isPrimary?` + `displayOrder?`. First image becomes
    primary. Max 20 per service.
  - `GET` - active images ordered by display order.
  - `POST {imageId}/set-primary` - swap the primary flag.
  - `DELETE {imageId}` - soft delete; if it was primary, the next image (by order) is promoted.
    A service may have zero images (unlike a location).

"Update service provider details" is already covered by Phase 2 (`PUT api/profiles/update-service-provider`,
multipart, syncs covered cities) - no new work in Stage A.

New shared: `Common/Security/ServiceProviderRequestStatuses.cs` (`Pending/Accepted/Rejected/Cancelled`),
`Common/Security/ServiceBookingStatuses.cs` (`Confirmed/Completed/Cancelled`),
`IAssetFileStorage.SaveServiceImageAsync`.

Implemented files:

- `FilmMaker.Application\Features\ServiceProvider\Common\CurrentServiceProviderGuard.cs`
- `FilmMaker.Application\Features\ServiceProvider\Dashboard\GetServiceProviderDashboardCountsUseCase.cs`
- `FilmMaker.Application\Features\ServiceProvider\Services\Common\*`
  (`ServiceResponse`, `ServiceProjections`, `OwnedService`, `ServiceValidation`)
- `FilmMaker.Application\Features\ServiceProvider\Services\{Create,GetMine,GetById,Update,Delete}\*`
- `FilmMaker.Application\Features\ServiceProvider\Services\Images\{Add,GetForService,SetPrimary,Delete}\*`
- `FilmMaker\Controllers\ServiceProvider\{ServiceProviderDashboardController,ServiceProviderServicesController,ServiceProviderServiceImagesController}.cs`
- `FilmMaker\Storage\LocalAssetFileStorage.cs` (+ `SaveServiceImageAsync`)

Verification:

- `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  -> 0 warnings, 0 errors.

Next stages:

- Stage B: browse the catalog (shared endpoints for production company + location manager).
- Stage C: `ServiceProviderRequest` (send / cancel / view status) + provider accept / reject +
  `ServiceBooking` creation on accept + auto-cancel of sibling pending requests.

### Stage B: Service catalog browse (2026-09-03, compiles 0/0 via `.build-check`)

Buyer-facing browse of the provider catalog. One shared endpoint pair for both buyer roles -
`[Authorize(Roles = "ProductionCompany,LocationManager")]` - because the check is identical (an
authenticated buyer); no per-role controller split. Feature lives in
`FilmMaker.Application\Features\ServiceCatalog`. No profile guard needed - the use cases are a
pure read and take only `IFilmMakerDbContext`.

- `GET api/services` - active services whose provider is also active, newest first. Filters:
  `serviceTypeId`, `cityId` (provider covers that city via an active `ServiceProviderCity`),
  `maxPrice` (`startingPrice <= maxPrice`, nulls excluded), `keyword` (service name / description /
  provider name). Each row carries the primary image url and the provider id + name.
- `GET api/services/{id}` - detail: the service, its active images (ordered), and public provider
  info (`fullName`, `description`, service type, starting price, covered cities). **No IBAN.**
  Missing / inactive service or inactive provider -> `NotFound`.

Implemented files:

- `FilmMaker.Application\Features\ServiceCatalog\Common\{ServiceCatalogResponse,ServiceCatalogProjections}.cs`
- `FilmMaker.Application\Features\ServiceCatalog\Browse\BrowseServiceCatalogUseCase.cs`
- `FilmMaker.Application\Features\ServiceCatalog\GetById\GetCatalogServiceByIdUseCase.cs`
- `FilmMaker\Controllers\ServiceCatalogController.cs`

Verification:

- `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  -> 0 warnings, 0 errors.

Next stage:

- Stage C: `ServiceProviderRequest` (buyer sends to a chosen provider / cancels / views status) +
  provider accept / reject + `ServiceBooking` on accept + auto-cancel of sibling pending requests.

### Stage C: Provider request chain (2026-09-03, compiles 0/0 via `.build-check`)

The `ServiceRequest -> ServiceProviderRequest -> ServiceBooking` chain (deferred from Phase 4
Chunk D). Feature `FilmMaker.Application\Features\ServiceProviderRequests` holds both sides.

**Buyer side** - route `api/service-requests/{serviceRequestId}/provider-requests`,
`[Authorize(Roles = "ProductionCompany,LocationManager")]`. The buyer is whoever created the
service request (`RequestedByUserId == currentUser`) - role-agnostic, via `OwnedServiceRequest`.
A missing service request and one created by someone else return the same `NotFound`.

- `POST` - `{ serviceProviderId, serviceId }`. The service request must be active and not already
  fulfilled (`409` if a booking exists); the provider must be active; the service must be active
  and belong to that provider; no existing pending request to the same provider for this service
  request (`409`). Creates a `Pending` `ServiceProviderRequest` stamped with `SentByUserId` +
  `SentByRole`; notifies the provider. Multiple providers may be sent the same service request in
  parallel.
- `GET ?status=` - every provider request the buyer sent for this service request, newest first.
- `POST {id}/cancel` - withdraw a still-`Pending` request -> `Cancelled` (`409` otherwise);
  notifies the provider.

**Provider side** - route `api/service-provider/requests`, `ServiceProvider` role,
`CurrentServiceProviderGuard`.

- `GET ?status=` - the provider's inbox (requests addressed to them), newest first.
- `GET {id}` - full detail with context: project, location, production company, `sentByRole` /
  `sentByUserId`, service request details + dates. (Covers the doc's "view request initiator /
  related production company / project / location".)
- `POST {id}/accept` - the request must be `Pending`; the parent service request must still be
  active; no active booking may already exist for it (`409` - the double-accept race guard).
  Sets the request `Accepted`, creates a `ServiceBooking` (`Confirmed`, `AgreedPrice` =
  `service.StartingPrice`, project / location / dates copied from the service request), and
  auto-cancels every other still-`Pending` request for the same service request (state
  `Cancelled`, not `Rejected`) with a notification to those providers. Notifies the buyer.
- `POST {id}/reject` - optional `{ rejectionReason? }`; the request must be `Pending` ->
  `Rejected`; notifies the buyer.

New shared: `NotificationTypes.ServiceProviderRequest{Created,Accepted,Rejected,Cancelled}` +
`NotificationRelatedEntityTypes.ServiceProviderRequest`.

**Known race (deferred to hardening):** the "one service request -> at most one booking" rule is
enforced by an in-code check inside the accept use case. Two providers accepting within the same
few milliseconds could both pass the check. A unique index on `ServiceBooking.ServiceRequestId`
(active rows) would close it fully - logged in `known-issues-to-fix-later`, consistent with how
the project already treats the lookup-name uniqueness race.

Implemented files:

- `FilmMaker.Application\Features\ServiceProviderRequests\Common\*`
  (`ServiceProviderRequestResponse`, `ServiceProviderRequestProjections`, `OwnedServiceRequest`)
- `FilmMaker.Application\Features\ServiceProviderRequests\{Send,Cancel,GetForServiceRequest}\*` (buyer)
- `FilmMaker.Application\Features\ServiceProviderRequests\{GetIncoming,GetIncomingById,Respond}\*` (provider)
- `FilmMaker\Controllers\ServiceRequestProviderRequestsController.cs` (buyer)
- `FilmMaker\Controllers\ServiceProvider\ServiceProviderRequestsController.cs` (provider)

Verification:

- `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\Suhaib\source\FilmMaker\.build-check\`
  -> 0 warnings, 0 errors.

This completes **Phase 8**. Next: Phase 9 (Booking / Digital Contract / Payment / Escrow).

---

## Hardening pass — bugs found by API smoke-testing (2026-09-04)

User ran a full curl-based smoke test across Phases 1-6 + 8 (Swagger extension wasn't connected).
Findings tracked in memory `known-issues-to-fix-later`. Fixing 7 confirmed issues in staged chunks.

### Stage A: Service request cancel guard + date-overlap dedupe (2026-09-04, compiles 0/0)

- `CancelServiceRequestUseCase` - blocks cancelling a `ServiceRequest` that has an active
  `ServiceBooking` (`409` "This service request has an active booking and cannot be cancelled.").
- `RequestValidation.DateRangesConflict` (new, shared) - the active-duplicate check on
  `CreateServiceRequestUseCase` (PC) and `CreateServiceRequestForProjectUseCase` (LM) now blocks
  only when the new request's dates actually overlap an existing active one for the same
  (project, location, serviceType); either side missing a full date range still blocks
  (ambiguous - can't prove no overlap).

### Stage B: Unified UTC timestamps (2026-09-04, compiles 0/0)

- New `FilmMakerDbContext.Audit.cs` (partial class) overrides `SaveChangesAsync`: every `Added`
  entity gets `CreatedAt = DateTime.UtcNow` stamped in code (overriding the SQL `getdate()`
  column default), every `Modified` entity gets `UpdatedAt = DateTime.UtcNow`. One place, covers
  every table with those columns - `CreatedAt` and `UpdatedAt` no longer end up ~3h apart on the
  same row.

Verification: `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=...\.build-check\` -> 0/0
for both stages.

Next: Stage C (archived project closes assignment accept + operational access), Stage D
(auto-cancel pending requests on deactivate/archive), Stage E (lookup deactivation guard +
restore + admin visibility).

### Stage C: Archived project closes assignment respond + operational access (2026-09-04, compiles 0/0)

- `RespondToAssignmentUseCase` - loads the assignment with `.Include(a => a.Project)`; if
  `!assignment.Project.IsActive` -> `409` "This project has been archived and can no longer be
  responded to." (blocks accept/reject on an archived project's pending assignment).
- `AcceptedProjectAssignment.LoadForManagerAsync` (the gate used everywhere in Phase 6) - added
  `assignment.Project.IsActive` to the query filter, so even an assignment accepted *before*
  archiving loses operational access the moment the project is archived.

### Stage D: Auto-cancel pending requests on deactivate/archive (2026-09-04, compiles 0/0)

- `ArchiveLocationUseCase` - archiving a location now auto-cancels every `Pending`
  `BookingRequest`/`VisitRequest` against it (-> `Cancelled`, notifies the requester "The location
  is no longer available."). New `NotificationTypes.BookingRequestCancelled` /
  `VisitRequestCancelled`.
- `RespondToBookingRequestUseCase` / `RespondToVisitRequestUseCase` - accept now also checks the
  location is still active (`409` "This location is no longer available.") as a race guard.
- `DeleteServiceUseCase` - deactivating a service now auto-cancels every `Pending`
  `ServiceProviderRequest` against it (-> `Cancelled`, notifies the sender, reuses
  `NotificationTypes.ServiceProviderRequestCancelled`).
- `RespondToServiceProviderRequestUseCase` - accept now also checks the service is still active
  (`409` "This service is no longer available.") as a race guard.

Next: Stage E (lookup deactivation in-use guard + restore + admin visibility) - the last stage.

### Stage E: Lookup deactivation in-use guard (2026-09-04, compiles 0/0)

Scope trimmed per user decision: in-use guard only, no restore endpoint, no admin visibility of
inactive rows (both dropped as unnecessary once the guard exists).

Each of the 6 `Deactivate<X>UseCase` now checks every table that references it (only active rows
count) before deactivating -> `409` "This <X> is in use and cannot be deactivated." otherwise:

- **Country**: `Cities.CountryId`, `ProductionCompanyProfiles.CountryId`
- **City**: `Locations.CityId`, `LocationManagerCities.CityId`, `ProductionCompanyProfiles.CityId`, `ServiceProviderCities.CityId`
- **ServiceType**: `Services.ServiceTypeId`, `ServiceProviderProfiles.ServiceTypeId`, `ServiceRequests.ServiceTypeId`
- **ProjectType**: `Projects.ProjectTypeId`, `ProductionCompanyProductionTypes.ProjectTypeId`
- **JobTitle**: `ItineraryCrewMembers.JobTitleId`
- **LocationType**: `Locations.LocationTypeId`

This completes all 7 items from the 2026-09-04 API smoke-test round (Stages A-E). See
`known-issues-to-fix-later` memory for the full before/after record.

---

## Phase 7: Location Management Assignment Workflow (2026-09-04, compiles 0/0)

Built after all in one go, per user request, then tested by user before the hardening pass this
session ran. A location manager asks a location owner directly for permission to manage that
location - independent of any production-company project (a separate axis from Phase 4-6's
project-assignment workflow). Zero migration - `LocationManagementAssignments` already existed in
the schema.

New shared: `Common/Security/LocationManagementStatuses.cs` (`Pending/Accepted/Rejected/Cancelled`,
`All`, `Live` = Pending+Accepted, `IsKnown`).
`NotificationTypes.LocationManagementRequest{Created,Accepted,Rejected,Cancelled}` +
`NotificationRelatedEntityTypes.LocationManagementAssignment`.

**Rule:** a location may have only one *live* (Pending or Accepted) management assignment at a
time (mirrors Phase 4 Chunk C's "one live project assignment" rule) - simpler than a
multi-request/first-accept-wins race, and means at most one pending request ever needs closing
when a location is archived.

### Stage 1 - the handshake

- `Features/LocationManager/ManagementRequests/{Common,Create,GetMine,Cancel}`
- `Features/LocationOwner/ManagementRequests/{Common,GetForOwner,Respond}`
- `POST api/location-manager/locations/{locationId}/management-requests` - `{ requestMessage? }`.
  Location must be active; location must not already have a live assignment (`409`). Notifies the
  owner.
- `GET api/location-manager/management-requests?status=` - the manager's own requests.
- `POST api/location-manager/management-requests/{id}/cancel` - withdraw a `Pending` request;
  notifies the owner.
- `GET api/location-owner/management-requests?status=` - requests against any of the owner's
  locations.
- `POST api/location-owner/management-requests/{id}/accept` / `/reject` - one use case
  (`RespondToManagementRequestUseCase` + `ManagementRequestDecision` enum), must be `Pending`;
  accept also re-checks the location is still active. Notifies the manager either way.

### Stage 2 - "my managed locations" (closes the item deferred from Phase 6)

- `Features/LocationManager/ManagementRequests/GetManagedLocations/GetManagedLocationsUseCase.cs`
- `GET api/location-manager/managed-locations` - every location the manager holds an `Accepted`
  assignment for (and the location is still active).

### Stage 3 - delegated booking/visit response (the assignment does something)

- New gate `Features/LocationManager/Common/AcceptedLocationManagementAssignment.cs` (mirrors
  `AcceptedProjectAssignment`) - requires an `Accepted`, active assignment whose location is
  active.
- `Features/LocationManager/ManagedLocations/{BookingRequests,VisitRequests}/{GetForLocation,Respond}`
- `GET api/location-manager/managed-locations/{locationId}/booking-requests?status=` /
  `.../visit-requests?status=` - every request for that location.
- `POST .../booking-requests/{id}/accept` / `/reject`, `.../visit-requests/{id}/accept` / `/reject`
  - a manager with an accepted management assignment responds on the owner's behalf. Mirrors the
  owner's own `Respond*UseCase`s exactly; reuses `OwnerBookingRequestResponse` /
  `OwnerVisitRequestResponse` and their projections. Notifies the original requester either way.

### Consistency with the 2026-09-04 hardening pass

`ArchiveLocationUseCase` was extended (same change set) to also auto-cancel any `Pending`
`LocationManagementAssignment` for the archived location, notifying the manager - same pattern
already applied there to `BookingRequest`/`VisitRequest`.

Verification: `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=...\.build-check\` -> 0
warnings, 0 errors on the first attempt covering all three stages together.

---

## Phase 11: Admin And Moderation Workflow (2026-09-06, compiles 0/0)

Most of Phase 11 was already done: the six "Manage <lookup>" groups are the Phase 1 lookup
controllers (Admin-gated) and "Review verification requests" is Phase 2 Part 6. The only new work
is **moderation actions**.

Zero migration - `ModerationActions` already existed.

New shared: `Common/Security/ModerationTargetTypes.cs` (`User, Location, Service, LocationMedia,
ServiceImage`), `Common/Security/ModerationActionTypes.cs` (`Disable, Enable, Hide, Delete,
Restore`). New `Features/Admin/Common/CurrentAdminGuard.cs` (returns the `AdminProfile` snapshot -
its `Id` is what `ModerationAction.AdminId` stores; the pre-existing `AdminVerificationReviewGuard`
returns a `User` because that FK is keyed differently).

### Schema reality

Every moderatable entity has just one toggle: `IsActive` (no separate `IsHidden`). So
`Disable`/`Delete` both set `IsActive = false` and `Enable`/`Restore` both set `IsActive = true` -
the verbs are kept only for the audit label. `Hide` is supported **only for a Location**
(`IsThisLocationPublic = false`, entity stays active); for any other target it returns `400` "Hide
is not supported for ...".

### Endpoints - `api/admin/moderation-actions`, Admin role

- `POST` - `{ targetEntityType, targetEntityId, actionType, reason? }`. Validates both enums;
  resolves the target (`404` if missing); applies the effect and writes the `ModerationAction`
  row in one transaction. `409` if the action is a no-op (already active/inactive/hidden).
  **User rules:** an `Admin`-role user cannot be moderated (`403`); an admin cannot moderate their
  own account (`403`).
- `GET ?targetEntityType=&targetEntityId=&actionType=` - the moderation log, newest first,
  optional filters (enum values validated).
- `GET {id}` - one log entry.

Implemented files:

- `FilmMaker.Application\Features\Admin\Common\CurrentAdminGuard.cs`
- `FilmMaker.Application\Features\Admin\ModerationActions\{Common,Create,GetAll,GetById}\*`
- `FilmMaker\Controllers\Admin\AdminModerationActionsController.cs`

Verification: `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=...\.build-check\` -> 0/0.

---

## Phase 10: Communication - chat REST layer (2026-09-06, compiles 0/0)

The notification half of Phase 10 was done in Phase 3. This adds the messaging half. The
requirements doc does not specify a delivery mechanism (no SignalR / real-time / polling mention);
built as REST first per best practice - a SignalR push layer can be added on top later without
changing these endpoints. Zero migration.

`Message.IsRead` is a single flag on the message (not per-recipient), so "read" means "read by a
recipient" - fits 1-on-1, acceptable for groups.

New: `NotificationTypes.NewMessage`, `NotificationRelatedEntityTypes.Conversation`.
Shared guard `Features/Conversations/Common/ActiveParticipant.cs` (current user is an active
participant of the conversation; a missing conversation and a non-membership both return the same
`NotFound`; returns the conversation's `IsActive`).

### Endpoints - `[Authorize]` (any signed-in user)

- `POST api/conversations` - `{ participantUserIds: [..] }`. At least one other, all active users.
  A two-person conversation that already exists between exactly those two is returned instead of
  creating a duplicate.
- `GET api/conversations` - my conversations, most-recently-active first, each with participant
  list, last-message preview, `lastMessageAt`, `unreadCount`.
- `GET api/conversations/{id}` - detail (participants). `ActiveParticipant` gated.
- `POST api/conversations/{id}/participants` - `{ userIds: [..] }` - an active participant adds
  active users (rejoins a row for someone who had left rather than duplicating it).
- `POST api/conversations/{id}/leave` - leave; if fewer than two active participants remain the
  conversation is closed (`IsActive = false`).
- `POST api/conversations/{id}/messages` - `{ content }` (required, <= 4000). Conversation must be
  active. Bumps `Conversation.UpdatedAt`; sends a `NewMessage` notification to every other active
  participant.
- `GET api/conversations/{id}/messages` - messages, oldest first.
- `POST api/conversations/{id}/messages/{messageId}/read` - a non-sender participant marks one
  message read (idempotent; sender is blocked with `409`).
- `POST api/conversations/{id}/messages/read-all` - mark every unread incoming message read.

Implemented files:

- `FilmMaker.Application\Features\Conversations\Common\{ConversationResponse,ConversationProjections,ActiveParticipant}.cs`
- `FilmMaker.Application\Features\Conversations\{Create,GetMine,GetById,AddParticipants,Leave}\*`
- `FilmMaker.Application\Features\Conversations\Messages\{Send,GetForConversation,MarkRead,MarkAllRead}\*`
- `FilmMaker\Controllers\{ConversationsController,ConversationMessagesController}.cs`

Verification: `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=...\.build-check\` -> 0/0.

Remaining for Phase 10: the SignalR real-time push layer (optional, on top of these endpoints).

### Phase 10: SignalR real-time layer (2026-09-06, compiles 0/0)

A push layer on top of the REST chat endpoints - the REST endpoints stay the source of truth
(a message is persisted before it is pushed); real-time delivery is best-effort (wrapped in
try/catch in the use cases, never fails the request).

Clean-architecture split: `IChatRealtimeNotifier` (Application `Abstractions/Realtime/`) is
implemented by `SignalRChatRealtimeNotifier` (API `Realtime/`) over `IHubContext<ChatHub>`. The
Application layer has no SignalR dependency.

- **Hub:** `ChatHub` at `/hubs/chat`, `[Authorize]`. Server -> client events: `ReceiveMessage`
  (the `MessageResponse` DTO), `MessagesRead` (`{ conversationId, messageIds, readByUserId }`),
  `UserTyping` (`{ conversationId, userId }`). Client -> server: `Typing(conversationId)` -
  verifies the caller is an active participant, then broadcasts `UserTyping` to the other
  participants (ephemeral, nothing stored).
- **User targeting:** `Clients.Users([...])` by numeric user id. `NameIdentifierUserIdProvider`
  (`IUserIdProvider`) resolves the id from the `NameIdentifier` / `sub` claim so recipients get
  pushes even for conversations they don't currently have open.
- **Auth over WebSocket:** `PostConfigure<JwtBearerOptions>` in `Program.cs` reads the JWT from
  the `access_token` query-string parameter for requests under `/hubs/chat` (WebSocket can't send
  an Authorization header).
- **CORS:** new `FilmMakerCors` policy driven by `Cors:AllowedOrigins` (string array in config).
  A browser SignalR client sends credentials, so the policy uses `WithOrigins(...)` +
  `AllowCredentials()` when origins are configured; empty config = no cross-origin (same-origin,
  e.g. Swagger, still works). `app.UseCors(...)` added before `UseAuthentication`.
- Wired into `SendMessageUseCase` (push `ReceiveMessage` to other participants),
  `MarkMessageReadUseCase` / `MarkAllMessagesReadUseCase` (push `MessagesRead`).

No NuGet added - SignalR ships in the ASP.NET Core shared framework.

Files: `FilmMaker.Application\Abstractions\Realtime\IChatRealtimeNotifier.cs`,
`FilmMaker\Realtime\{ChatHub,SignalRChatRealtimeNotifier,NameIdentifierUserIdProvider}.cs`,
`FilmMaker\Program.cs` (SignalR + CORS + JWT-from-query wiring).

**This completes Phase 10.** Only Phase 9 (financial workflow) remains.

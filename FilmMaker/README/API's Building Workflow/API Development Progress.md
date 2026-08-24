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
- `FilmMaker.Application\Features\Lookups\Countries\Common\CountryValidation.cs`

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
- Country name is validated as required and limited to 100 characters according to the database configuration.

Architecture note:

- The original implementation placed EF queries, validation, entity creation, and `SaveChangesAsync` inside `CountriesController`.
- This was corrected by moving that logic into `FilmMaker.Application\Features\Lookups\Countries`.
- No Repository Pattern, Unit of Work, or MediatR was introduced.

Verification:

- Compile verification passed using an alternate output path:
  - `dotnet build FilmMaker\FilmMaker.API.csproj -p:OutputPath=C:\Users\User\source\repos\FilmMaker\.build-check\`
  - Result: 0 warnings and 0 errors.

### Part 2: Cities

Status:

- Completed

### Part 3: LocationTypes

Status:

- Completed

### Part 4: ServiceTypes

Status:

- Completed

### Part 5: ProjectTypes

Status:

- Completed

### Part 6: JobTitles

Status:

- Completed

Phase 1 result:

- Foundation lookup APIs are completed.
- The project can move to Phase 2: Identity, Roles, Profiles, And Verification.

Next recommended phase:

- Phase 2: Identity, Roles, Profiles, And Verification.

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

Next recommended part:

- Phase 2 Part 6: Admin Verification Review.

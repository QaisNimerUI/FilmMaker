# Profile Use Cases

This folder contains Application-layer use cases for role profile workflows.

Controllers must stay thin. They should receive HTTP requests, call these use cases, and translate `ApplicationResult<T>` into HTTP responses.

All Profile endpoints must return a clear `message` in success and failure responses.

## Current Use Cases

### Current Profile Read

Path:

- `GetMyProfile\GetMyProfileUseCase.cs`

Responsibilities:

- Read the current authenticated user through `ICurrentUserService`.
- Return the profile that matches `Users.Role`.
- Never accept `UserId` from the request.
- Return role-specific DTO data.
- Location Manager response includes selected active cities.
- Service Provider response includes service type and selected active cities.
- Production Company response includes country, city, and selected active production types.

### Admin Profile Creation

Path:

- `Admin\Create\CreateAdminProfileUseCase.cs`

Responsibilities:

- Read the current user through `ICurrentUserService`.
- Ensure the current user exists and is active.
- Ensure the current user role is `Admin`.
- Validate `FullName`.
- Prevent duplicate admin profile creation for the same user.
- Create `AdminProfile`.

### Admin Profile Update

Path:

- `Admin\Update\UpdateAdminProfileUseCase.cs`

Responsibilities:

- Ensure the current user role is `Admin`.
- Update only the current user's active admin profile.
- Validate `FullName`.

### Location Manager Profile Creation

Path:

- `LocationManagers\Create\CreateLocationManagerProfileUseCase.cs`

Responsibilities:

- Read the current user through `ICurrentUserService`.
- Ensure the current user role is `LocationManager`.
- Validate profile input.
- Prevent duplicate profile creation.
- Validate selected active cities.
- Create `LocationManagerProfile`.
- Create related `LocationManagerCities`.

### Location Manager Profile Update

Path:

- `LocationManagers\Update\UpdateLocationManagerProfileUseCase.cs`

Responsibilities:

- Ensure the current user role is `LocationManager`.
- Update only the current user's active Location Manager profile.
- Validate profile input.
- Validate selected active cities.
- Sync `LocationManagerCities` by activating selected cities and deactivating removed cities.

### Location Owner Profile Creation

Path:

- `LocationOwners\Create\CreateLocationOwnerProfileUseCase.cs`

Responsibilities:

- Read the current user through `ICurrentUserService`.
- Ensure the current user role is `LocationOwner`.
- Validate profile input.
- Prevent duplicate profile creation.
- Create `LocationOwnerProfile`.

### Location Owner Profile Update

Path:

- `LocationOwners\Update\UpdateLocationOwnerProfileUseCase.cs`

Responsibilities:

- Ensure the current user role is `LocationOwner`.
- Update only the current user's active Location Owner profile.
- Validate `FullName` and `Iban`.

### Production Company Profile Creation

Path:

- `ProductionCompanies\Create\CreateProductionCompanyProfileUseCase.cs`

Responsibilities:

- Read the current user through `ICurrentUserService`.
- Ensure the current user role is `ProductionCompany`.
- Validate profile input.
- Prevent duplicate profile creation.
- Validate active country.
- Validate active city and city-country relationship.
- Validate selected active production types.
- Prevent duplicate production type ids.
- Accept an optional uploaded logo file through Application `AssetFile`.
- Save the logo through `IAssetFileStorage`.
- Store only the returned logo path in `ProductionCompanyProfiles.Logo`.
- Create `ProductionCompanyProfile`.
- Create related `ProductionCompanyProductionTypes`.

### Production Company Profile Update

Path:

- `ProductionCompanies\Update\UpdateProductionCompanyProfileUseCase.cs`

Responsibilities:

- Ensure the current user role is `ProductionCompany`.
- Update only the current user's active Production Company profile.
- Validate active country.
- Validate active city and city-country relationship.
- Validate selected active production types.
- Sync `ProductionCompanyProductionTypes` by activating selected types and deactivating removed types.
- Save a new uploaded logo through `IAssetFileStorage` when `LogoFile` is provided.
- Keep the old logo path when no new logo file is provided.

### Service Provider Profile Creation

Path:

- `ServiceProviders\Create\CreateServiceProviderProfileUseCase.cs`

Responsibilities:

- Read the current user through `ICurrentUserService`.
- Ensure the current user role is `ServiceProvider`.
- Validate profile input.
- Prevent duplicate profile creation.
- Validate active service type.
- Validate selected active cities.
- Accept an optional uploaded profile image file through Application `AssetFile`.
- Save the profile image through `IAssetFileStorage`.
- Store only the returned profile image path in `ServiceProviderProfiles.ProfileImage`.
- Create `ServiceProviderProfile`.
- Create related `ServiceProviderCities`.

### Service Provider Profile Update

Path:

- `ServiceProviders\Update\UpdateServiceProviderProfileUseCase.cs`

Responsibilities:

- Ensure the current user role is `ServiceProvider`.
- Update only the current user's active Service Provider profile.
- Validate active service type.
- Validate selected active cities.
- Sync `ServiceProviderCities` by activating selected cities and deactivating removed cities.
- Save a new uploaded profile image through `IAssetFileStorage` when `ProfileImageFile` is provided.
- Keep the old profile image path when no new profile image file is provided.

## Shared Files

Path:

- `Common`

Files:

- `ProfileCreatedResponse.cs`
- `ProfileUpdatedResponse.cs`
- `ProfileValidation.cs`
- `CurrentUserProfileGuard.cs`

Purpose:

- Shared profile response model.
- Shared profile responses include a success `message`.
- Shared input validation helpers.
- Shared current-user role guard for profile creation use cases.

## Architecture Rule

Profile business logic belongs here, not in `ProfilesController`.

The controller should not:

- Query EF Core directly.
- Create domain entities directly.
- Check duplicate profiles directly.
- Validate lookup relationships directly.
- Save database changes directly.
- Save uploaded files directly when a use case owns that workflow decision.

Those responsibilities belong to Application use cases.

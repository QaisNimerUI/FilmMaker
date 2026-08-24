# Application Abstractions

This folder contains the contracts that the Application layer depends on.

The purpose of this folder is to keep the Application layer independent from Infrastructure details such as EF Core implementation, JWT generation, password hashing implementation, HTTP claim reading, and local/static file storage.

## Current Structure

Current subfolders:

- `Authentication`
- `Persistence`
- `Storage`

## `Authentication`

This folder contains authentication-related interfaces.

### `ICurrentUserService.cs`

Defines how Application code can read the currently authenticated user.

Exposed members:

- `long UserId`
- `string? Role`
- `bool IsAuthenticated`

Current meaning:

- This is only an abstraction.
- It allows future use cases to access current user identity and role without directly depending on `HttpContext`.
- The current implementation is `FilmMaker.Infrastructure\Authentication\CurrentUserService.cs`.

Expected future use:

- Business use cases should use this interface when they need the logged-in user's id or role.
- The implementation reads claims created by the JWT authentication system.

### `IJwtGenerator.cs`

Defines JWT token generation.

Method:

- `string GenerateToken(User user)`

Current meaning:

- Application code can request a token without knowing how the JWT is built.
- The implementation exists in `FilmMaker.Infrastructure\Authentication\JwtTokenGenerator.cs`.

### `IPasswordHash.cs`

Defines password hashing and password verification.

Methods:

- `string Hash(string Password)`
- `bool IsHashed(string HashedPassword, string Password)`

Current meaning:

- Application code can hash and verify passwords without depending directly on ASP.NET Identity classes.
- The implementation exists in `FilmMaker.Infrastructure\Authentication\PasswordHasher.cs`.

## `Persistence`

This folder contains persistence-related interfaces.

### `IFilmMakerDbContext.cs`

Defines the Application-facing database context contract.

It exposes `DbSet<T>` properties for all scaffolded Film Maker database models, including:

- Users and role profiles
- Verification requests
- Lookup tables
- Locations and location media
- Location Manager coverage and assignment tables
- Projects and project assignments
- Booking requests
- Visit requests
- Digital contracts
- Contract approvals
- Payments
- Escrow transactions
- Cancellation requests
- Services
- Service images
- Service requests
- Service provider requests
- Service bookings
- Itineraries
- Itinerary stops
- Itinerary crew members
- Itinerary drivers
- Itinerary vehicles
- Conversations
- Conversation participants
- Messages
- Notifications
- Moderation actions

It also exposes:

- `Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)`

Current meaning:

- Application use cases can directly use EF Core through this abstraction.
- The runtime implementation is `FilmMaker.Infrastructure\Persistence\FilmMakerDbContext`.
- This matches the project decision to use direct EF Core access through `IFilmMakerDbContext` unless a repository is explicitly introduced later for a justified reusable or complex data-access case.

## `Storage`

This folder contains file-storage related interfaces.

### `IAssetFileStorage.cs`

Defines how Application use cases can save uploaded asset files without depending directly on ASP.NET Core `IFormFile`, `IWebHostEnvironment`, or local filesystem details.

Types:

- `AssetFile`
- `IAssetFileStorage`

Current use:

- Production Company profile creation accepts an uploaded logo file from the API layer.
- Service Provider profile creation/update accepts an uploaded profile image file from the API layer.
- Verification request submission accepts uploaded identity and IBAN document files from the API layer.
- The controller converts `IFormFile` to `AssetFile`.
- The Application use case saves the file through `IAssetFileStorage`.
- The runtime implementation stores the file under API `wwwroot/assets` and returns a relative path to store in the database.

## How Future APIs Should Use This Folder

When building APIs:

- Do not create a repository automatically.
- Use `IFilmMakerDbContext` in Application use cases.
- Use `IJwtGenerator` when issuing JWT tokens.
- Use `IPasswordHash` when hashing or verifying passwords.
- Use `ICurrentUserService` when APIs or use cases need the logged-in user's id or role.
- Use `IAssetFileStorage` when a use case needs to save an uploaded asset file.

Controllers should not use these abstractions directly for business workflows when an Application use case exists. Controllers should call the use case, and the use case should use these abstractions.

## Current Status

This folder is scaffolding/application-contract infrastructure.

It does not contain business workflow logic yet.

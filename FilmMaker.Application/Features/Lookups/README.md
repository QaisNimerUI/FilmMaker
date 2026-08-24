# Lookup Use Cases

This folder contains Application-layer use cases for lookup APIs.

Controllers under `FilmMaker\Controllers\Lookups` must stay thin. They should only handle HTTP routing, authorization attributes, call Application use cases, and map Application results to HTTP responses.

## Countries

Path:

- `Countries`

Current use cases:

- `GetAll\GetCountriesUseCase.cs`
- `GetById\GetCountryByIdUseCase.cs`
- `Create\CreateCountryUseCase.cs`
- `Update\UpdateCountryUseCase.cs`
- `Deactivate\DeactivateCountryUseCase.cs`

Responsibilities:

- Return active countries.
- Return active country by id.
- Validate country name.
- Create country.
- Update country.
- Deactivate country through `IsActive = false`.

## Architecture Rule

Lookup controllers should not:

- Inject `IFilmMakerDbContext`.
- Query EF Core directly.
- Create entities directly.
- Save database changes directly.
- Hold validation helpers for lookup business/input rules.

Those responsibilities belong to Application lookup use cases.

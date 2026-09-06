using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using FilmMaker.Application.Features.Lookups.Countries.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.Countries.Update;

/// <summary>
/// Partial update: a field left out (or sent as <c>null</c>) keeps its current value.
/// </summary>
public sealed record UpdateCountryRequest(string? Name);

public sealed class UpdateCountryUseCase
{
    private readonly IFilmMakerDbContext _context;

    public UpdateCountryUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<CountryResponse>> ExecuteAsync(
        long id,
        UpdateCountryRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Name is not null)
        {
            var validationError = LookupValidation.Name(request.Name, "Country");
            if (validationError is not null)
            {
                return ApplicationResult<CountryResponse>.Failure(validationError);
            }
        }

        var country = await _context.Countries
            .FirstOrDefaultAsync(country => country.Id == id && country.IsActive, cancellationToken);

        if (country is null)
        {
            return ApplicationResult<CountryResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Country was not found or is inactive."));
        }

        if (request.Name is not null)
        {
            var name = request.Name.Trim();

            var nameTaken = await _context.Countries
                .AnyAsync(
                    other => other.Id != id && other.IsActive && other.Name == name,
                    cancellationToken);

            if (nameTaken)
            {
                return ApplicationResult<CountryResponse>.Failure(
                    new ApplicationError(ApplicationErrorType.Conflict, "A country with this name already exists.", "name"));
            }

            country.Name = name;
        }

        country.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<CountryResponse>.Success(new CountryResponse(
            country.Id,
            country.Name,
            country.IsActive,
            country.CreatedAt,
            country.UpdatedAt));
    }
}

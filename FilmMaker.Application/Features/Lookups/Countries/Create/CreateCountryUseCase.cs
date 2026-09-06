using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using FilmMaker.Application.Features.Lookups.Countries.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.Countries.Create;

public sealed record CreateCountryRequest(string Name);

public sealed class CreateCountryUseCase
{
    private readonly IFilmMakerDbContext _context;

    public CreateCountryUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<CountryResponse>> ExecuteAsync(
        CreateCountryRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = LookupValidation.Name(request.Name, "Country");
        if (validationError is not null)
        {
            return ApplicationResult<CountryResponse>.Failure(validationError);
        }

        var name = request.Name.Trim();

        // Name comparison is case-insensitive at the database level (default SQL Server collation).
        var nameTaken = await _context.Countries
            .AnyAsync(country => country.IsActive && country.Name == name, cancellationToken);

        if (nameTaken)
        {
            return ApplicationResult<CountryResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "A country with this name already exists.", "name"));
        }

        var country = new Country
        {
            Name = name,
            IsActive = true
        };

        _context.Countries.Add(country);
        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<CountryResponse>.Success(new CountryResponse(
            country.Id,
            country.Name,
            country.IsActive,
            country.CreatedAt,
            country.UpdatedAt));
    }
}

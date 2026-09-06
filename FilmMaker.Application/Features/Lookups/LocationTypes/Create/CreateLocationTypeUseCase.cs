using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using FilmMaker.Application.Features.Lookups.LocationTypes.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.LocationTypes.Create;

public sealed record CreateLocationTypeRequest(string Name, string? Description);

public sealed class CreateLocationTypeUseCase
{
    private readonly IFilmMakerDbContext _context;

    public CreateLocationTypeUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<LocationTypeResponse>> ExecuteAsync(
        CreateLocationTypeRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = LookupValidation.Name(request.Name, "Location type")
            ?? LookupValidation.Description(request.Description);

        if (validationError is not null)
        {
            return ApplicationResult<LocationTypeResponse>.Failure(validationError);
        }

        var name = request.Name.Trim();

        // Name comparison is case-insensitive at the database level (default SQL Server collation).
        var nameTaken = await _context.LocationTypes
            .AnyAsync(locationType => locationType.IsActive && locationType.Name == name, cancellationToken);

        if (nameTaken)
        {
            return ApplicationResult<LocationTypeResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "A location type with this name already exists.", "name"));
        }

        var locationType = new LocationType
        {
            Name = name,
            Description = LookupValidation.NormalizeDescription(request.Description),
            IsActive = true
        };

        _context.LocationTypes.Add(locationType);
        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<LocationTypeResponse>.Success(new LocationTypeResponse(
            locationType.Id,
            locationType.Name,
            locationType.Description,
            locationType.IsActive,
            locationType.CreatedAt,
            locationType.UpdatedAt));
    }
}

using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using FilmMaker.Application.Features.Lookups.LocationTypes.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.LocationTypes.Update;

/// <summary>
/// Partial update: only the fields present in the request are changed. A field left out (or sent
/// as <c>null</c>) keeps its current value. Send <c>Description</c> as an empty string to clear it.
/// </summary>
public sealed record UpdateLocationTypeRequest(string? Name, string? Description);

public sealed class UpdateLocationTypeUseCase
{
    private readonly IFilmMakerDbContext _context;

    public UpdateLocationTypeUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<LocationTypeResponse>> ExecuteAsync(
        long id,
        UpdateLocationTypeRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = (request.Name is null ? null : LookupValidation.Name(request.Name, "Location type"))
            ?? LookupValidation.Description(request.Description);

        if (validationError is not null)
        {
            return ApplicationResult<LocationTypeResponse>.Failure(validationError);
        }

        var locationType = await _context.LocationTypes
            .FirstOrDefaultAsync(locationType => locationType.Id == id && locationType.IsActive, cancellationToken);

        if (locationType is null)
        {
            return ApplicationResult<LocationTypeResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Location type was not found or is inactive."));
        }

        if (request.Name is not null)
        {
            var name = request.Name.Trim();

            var nameTaken = await _context.LocationTypes
                .AnyAsync(
                    other => other.Id != id && other.IsActive && other.Name == name,
                    cancellationToken);

            if (nameTaken)
            {
                return ApplicationResult<LocationTypeResponse>.Failure(
                    new ApplicationError(ApplicationErrorType.Conflict, "A location type with this name already exists.", "name"));
            }

            locationType.Name = name;
        }

        if (request.Description is not null)
        {
            locationType.Description = LookupValidation.NormalizeDescription(request.Description);
        }

        locationType.UpdatedAt = DateTime.UtcNow;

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

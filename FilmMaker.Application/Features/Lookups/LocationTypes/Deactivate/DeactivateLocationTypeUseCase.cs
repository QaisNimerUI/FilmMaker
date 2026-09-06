using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.LocationTypes.Deactivate;

public sealed class DeactivateLocationTypeUseCase
{
    private readonly IFilmMakerDbContext _context;

    public DeactivateLocationTypeUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<LookupDeactivatedResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var locationType = await _context.LocationTypes
            .FirstOrDefaultAsync(locationType => locationType.Id == id && locationType.IsActive, cancellationToken);

        if (locationType is null)
        {
            return ApplicationResult<LookupDeactivatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Location type was not found or is already inactive."));
        }

        var isInUse = await _context.Locations
            .AnyAsync(location => location.LocationTypeId == id && location.IsActive, cancellationToken);

        if (isInUse)
        {
            return ApplicationResult<LookupDeactivatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This location type is in use and cannot be deactivated."));
        }

        locationType.IsActive = false;
        locationType.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<LookupDeactivatedResponse>.Success(
            new LookupDeactivatedResponse("Location type deactivated successfully.", locationType.Id, locationType.IsActive));
    }
}

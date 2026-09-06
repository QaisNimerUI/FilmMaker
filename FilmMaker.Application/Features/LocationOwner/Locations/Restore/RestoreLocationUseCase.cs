using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Common;

namespace FilmMaker.Application.Features.LocationOwner.Locations.Restore;

public sealed class RestoreLocationUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public RestoreLocationUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<LocationStateResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<LocationStateResponse>.Failure(ownerResult.Errors.ToArray());
        }

        var locationResult = await OwnedLocation.LoadAsync(_context, id, ownerResult.Value!.Id, cancellationToken);
        if (!locationResult.IsSuccess)
        {
            return ApplicationResult<LocationStateResponse>.Failure(locationResult.Errors.ToArray());
        }

        var location = locationResult.Value!;

        if (location.IsActive)
        {
            return ApplicationResult<LocationStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Location is already active."));
        }

        location.IsActive = true;
        location.UpdatedAt = DateTime.UtcNow;
        location.UpdatedBy = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<LocationStateResponse>.Success(
            new LocationStateResponse("Location restored successfully.", location.Id, location.IsActive));
    }
}

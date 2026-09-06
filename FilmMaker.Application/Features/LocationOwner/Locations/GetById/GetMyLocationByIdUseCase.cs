using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.Locations.GetById;

public sealed class GetMyLocationByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyLocationByIdUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<LocationResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<LocationResponse>.Failure(ownerResult.Errors.ToArray());
        }

        var ownerId = ownerResult.Value!.Id;

        var location = await _context.Locations
            .AsNoTracking()
            .Where(location => location.Id == id && location.LocationOwnerId == ownerId)
            .Select(LocationProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        return location is null
            ? ApplicationResult<LocationResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Location was not found."))
            : ApplicationResult<LocationResponse>.Success(location);
    }
}

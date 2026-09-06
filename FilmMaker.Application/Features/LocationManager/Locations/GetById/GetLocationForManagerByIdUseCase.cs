using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.ProductionCompany.Locations.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Locations.GetById;

public sealed class GetLocationForManagerByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetLocationForManagerByIdUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<LocationBrowseDetailResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<LocationBrowseDetailResponse>.Failure(managerResult.Errors.ToArray());
        }

        var location = await _context.Locations
            .AsNoTracking()
            .Where(location => location.Id == id && location.IsActive && location.IsThisLocationPublic)
            .Select(LocationBrowseProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        return location is null
            ? ApplicationResult<LocationBrowseDetailResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Location was not found."))
            : ApplicationResult<LocationBrowseDetailResponse>.Success(location);
    }
}

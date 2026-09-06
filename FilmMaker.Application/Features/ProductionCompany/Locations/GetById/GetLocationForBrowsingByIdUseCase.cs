using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.Locations.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.Locations.GetById;

public sealed class GetLocationForBrowsingByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetLocationForBrowsingByIdUseCase(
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
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<LocationBrowseDetailResponse>.Failure(companyResult.Errors.ToArray());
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

using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.LocationManagers.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.LocationManagers.GetById;

public sealed class GetLocationManagerByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetLocationManagerByIdUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<LocationManagerBrowseDetailResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<LocationManagerBrowseDetailResponse>.Failure(companyResult.Errors.ToArray());
        }

        var manager = await _context.LocationManagerProfiles
            .AsNoTracking()
            .Where(manager => manager.Id == id && manager.IsActive)
            .Select(LocationManagerBrowseProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        return manager is null
            ? ApplicationResult<LocationManagerBrowseDetailResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Location manager was not found."))
            : ApplicationResult<LocationManagerBrowseDetailResponse>.Success(manager);
    }
}

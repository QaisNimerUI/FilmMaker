using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.LocationManagers.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.LocationManagers.Browse;

public sealed record BrowseLocationManagersFilter(
    long? CityId,
    decimal? MinRating,
    int? MinYearsExperience,
    string? Keyword);

public sealed class BrowseLocationManagersUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public BrowseLocationManagersUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<LocationManagerBrowseResponse>>> ExecuteAsync(
        BrowseLocationManagersFilter filter,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<LocationManagerBrowseResponse>>.Failure(companyResult.Errors.ToArray());
        }

        var query = _context.LocationManagerProfiles
            .AsNoTracking()
            .Where(manager => manager.IsActive);

        if (filter.CityId is not null)
        {
            query = query.Where(manager =>
                manager.LocationManagerCities.Any(city => city.IsActive && city.CityId == filter.CityId));
        }

        if (filter.MinRating is not null)
        {
            query = query.Where(manager => manager.Rating >= filter.MinRating);
        }

        if (filter.MinYearsExperience is not null)
        {
            query = query.Where(manager => manager.YearsOfExperience >= filter.MinYearsExperience);
        }

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword.Trim();
            query = query.Where(manager =>
                manager.FullName.Contains(keyword)
                || (manager.Bio != null && manager.Bio.Contains(keyword)));
        }

        var managers = await query
            .OrderByDescending(manager => manager.Rating)
            .ThenBy(manager => manager.FullName)
            .Select(LocationManagerBrowseProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<LocationManagerBrowseResponse>>.Success(managers);
    }
}

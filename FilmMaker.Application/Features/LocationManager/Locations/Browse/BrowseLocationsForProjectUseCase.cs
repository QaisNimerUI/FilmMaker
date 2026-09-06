using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.ProductionCompany.Locations.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Locations.Browse;

public sealed record BrowseLocationsForProjectFilter(
    long? CityId,
    long? CountryId,
    long? LocationTypeId,
    decimal? MinDailyPrice,
    decimal? MaxDailyPrice,
    decimal? MinHourlyPrice,
    decimal? MaxHourlyPrice,
    string? Keyword);

public sealed class BrowseLocationsForProjectUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public BrowseLocationsForProjectUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<LocationBrowseResponse>>> ExecuteAsync(
        long projectId,
        BrowseLocationsForProjectFilter filter,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<LocationBrowseResponse>>.Failure(managerResult.Errors.ToArray());
        }

        var assignmentResult = await AcceptedProjectAssignment.LoadForManagerAsync(
            _context, managerResult.Value!.Id, projectId, cancellationToken);

        if (!assignmentResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<LocationBrowseResponse>>.Failure(assignmentResult.Errors.ToArray());
        }

        var query = _context.Locations
            .AsNoTracking()
            .Where(location => location.IsActive && location.IsThisLocationPublic);

        if (filter.CityId is not null)
        {
            query = query.Where(location => location.CityId == filter.CityId);
        }

        if (filter.CountryId is not null)
        {
            query = query.Where(location => location.City.CountryId == filter.CountryId);
        }

        if (filter.LocationTypeId is not null)
        {
            query = query.Where(location => location.LocationTypeId == filter.LocationTypeId);
        }

        if (filter.MinDailyPrice is not null)
        {
            query = query.Where(location => location.DailyPrice >= filter.MinDailyPrice);
        }

        if (filter.MaxDailyPrice is not null)
        {
            query = query.Where(location => location.DailyPrice <= filter.MaxDailyPrice);
        }

        if (filter.MinHourlyPrice is not null)
        {
            query = query.Where(location => location.HourlyPrice >= filter.MinHourlyPrice);
        }

        if (filter.MaxHourlyPrice is not null)
        {
            query = query.Where(location => location.HourlyPrice <= filter.MaxHourlyPrice);
        }

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword.Trim();
            query = query.Where(location =>
                location.Name.Contains(keyword)
                || (location.Description != null && location.Description.Contains(keyword))
                || (location.Address != null && location.Address.Contains(keyword)));
        }

        var locations = await query
            .OrderByDescending(location => location.CreatedAt)
            .Select(LocationBrowseProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<LocationBrowseResponse>>.Success(locations);
    }
}

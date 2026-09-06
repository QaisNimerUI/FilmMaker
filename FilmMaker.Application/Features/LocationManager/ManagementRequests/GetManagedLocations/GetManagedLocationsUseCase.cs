using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.ManagementRequests.GetManagedLocations;

/// <summary>One location the current manager holds an accepted management assignment for.</summary>
public sealed record ManagedLocationResponse(
    long LocationId,
    string Name,
    long LocationTypeId,
    string LocationTypeName,
    long CityId,
    string CityName,
    decimal? DailyPrice,
    decimal? HourlyPrice,
    bool IsThisLocationPublic,
    string? PrimaryImageUrl,
    long AssignmentId,
    DateTime? ApprovedAt);

/// <summary>Every location the current manager is approved to manage directly for its owner.</summary>
public sealed class GetManagedLocationsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetManagedLocationsUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<ManagedLocationResponse>>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<ManagedLocationResponse>>.Failure(managerResult.Errors.ToArray());
        }

        var managerId = managerResult.Value!.Id;

        var locations = await _context.LocationManagementAssignments
            .AsNoTracking()
            .Where(assignment => assignment.LocationManagerId == managerId
                && assignment.IsActive
                && assignment.Status == LocationManagementStatuses.Accepted
                && assignment.Location.IsActive)
            .OrderByDescending(assignment => assignment.ApprovedAt)
            .Select(assignment => new ManagedLocationResponse(
                assignment.Location.Id,
                assignment.Location.Name,
                assignment.Location.LocationTypeId,
                assignment.Location.LocationType.Name,
                assignment.Location.CityId,
                assignment.Location.City.Name,
                assignment.Location.DailyPrice,
                assignment.Location.HourlyPrice,
                assignment.Location.IsThisLocationPublic,
                assignment.Location.LocationMedia
                    .Where(medium => medium.IsActive && medium.IsPrimary)
                    .Select(medium => medium.FileUrl)
                    .FirstOrDefault(),
                assignment.Id,
                assignment.ApprovedAt))
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<ManagedLocationResponse>>.Success(locations);
    }
}

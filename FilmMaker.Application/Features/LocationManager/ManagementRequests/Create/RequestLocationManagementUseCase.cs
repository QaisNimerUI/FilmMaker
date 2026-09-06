using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.ManagementRequests.Common;
using FilmMaker.Application.Features.Notifications.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.ManagementRequests.Create;

public sealed record RequestLocationManagementRequest(string? RequestMessage);

/// <summary>
/// A location manager asks a location's owner for permission to manage that location directly -
/// independent of any production-company project. A location may have only one live (Pending or
/// Accepted) management request at a time; the owner reviews it via the location-owner endpoints.
/// </summary>
public sealed class RequestLocationManagementUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public RequestLocationManagementUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ManagementRequestResponse>> ExecuteAsync(
        long locationId,
        RequestLocationManagementRequest request,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<ManagementRequestResponse>.Failure(managerResult.Errors.ToArray());
        }

        var managerId = managerResult.Value!.Id;

        var location = await _context.Locations
            .AsNoTracking()
            .Where(location => location.Id == locationId && location.IsActive)
            .Select(location => new { OwnerUserId = location.LocationOwner.UserId })
            .FirstOrDefaultAsync(cancellationToken);

        if (location is null)
        {
            return ApplicationResult<ManagementRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Location was not found or is inactive."));
        }

        var hasLiveAssignment = await _context.LocationManagementAssignments
            .AnyAsync(
                existing => existing.LocationId == locationId
                    && existing.IsActive
                    && LocationManagementStatuses.Live.Contains(existing.Status),
                cancellationToken);

        if (hasLiveAssignment)
        {
            return ApplicationResult<ManagementRequestResponse>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Conflict,
                    "This location already has an active management request or an assigned manager."));
        }

        var currentUserId = _currentUserService.UserId;

        var assignment = new LocationManagementAssignment
        {
            LocationManagerId = managerId,
            LocationId = locationId,
            RequestMessage = string.IsNullOrWhiteSpace(request.RequestMessage) ? null : request.RequestMessage.Trim(),
            Status = LocationManagementStatuses.Pending,
            RequestedAt = DateTime.UtcNow,
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.LocationManagementAssignments.Add(assignment);
        await _context.SaveChangesAsync(cancellationToken);

        NotificationWriter.Add(
            _context,
            location.OwnerUserId,
            NotificationTypes.LocationManagementRequestCreated,
            "New location management request",
            "A location manager requested permission to manage your location.",
            NotificationRelatedEntityTypes.LocationManagementAssignment,
            assignment.Id,
            currentUserId);

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.LocationManagementAssignments
            .AsNoTracking()
            .Where(saved => saved.Id == assignment.Id)
            .Select(ManagementRequestProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ManagementRequestResponse>.Success(response);
    }
}

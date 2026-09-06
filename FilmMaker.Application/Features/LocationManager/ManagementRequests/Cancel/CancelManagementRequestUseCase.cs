using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.ManagementRequests.Common;
using FilmMaker.Application.Features.Notifications.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.ManagementRequests.Cancel;

/// <summary>The manager withdraws a still-pending management request.</summary>
public sealed class CancelManagementRequestUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CancelManagementRequestUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ManagementRequestStateResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<ManagementRequestStateResponse>.Failure(managerResult.Errors.ToArray());
        }

        var assignment = await _context.LocationManagementAssignments
            .FirstOrDefaultAsync(
                assignment => assignment.Id == id && assignment.LocationManagerId == managerResult.Value!.Id,
                cancellationToken);

        if (assignment is null)
        {
            return ApplicationResult<ManagementRequestStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Management request was not found."));
        }

        if (!string.Equals(assignment.Status, LocationManagementStatuses.Pending, StringComparison.Ordinal))
        {
            return ApplicationResult<ManagementRequestStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Only a pending request can be cancelled."));
        }

        var currentUserId = _currentUserService.UserId;
        var now = DateTime.UtcNow;

        assignment.Status = LocationManagementStatuses.Cancelled;
        assignment.UpdatedAt = now;
        assignment.UpdatedBy = currentUserId;

        var ownerUserId = await _context.Locations
            .Where(location => location.Id == assignment.LocationId)
            .Select(location => location.LocationOwner.UserId)
            .FirstAsync(cancellationToken);

        NotificationWriter.Add(
            _context,
            ownerUserId,
            NotificationTypes.LocationManagementRequestCancelled,
            "Management request withdrawn",
            "The location manager withdrew their management request.",
            NotificationRelatedEntityTypes.LocationManagementAssignment,
            assignment.Id,
            currentUserId);

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ManagementRequestStateResponse>.Success(
            new ManagementRequestStateResponse("Management request cancelled successfully.", assignment.Id, assignment.Status));
    }
}

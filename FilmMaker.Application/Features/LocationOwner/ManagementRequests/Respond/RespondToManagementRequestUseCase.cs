using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.ManagementRequests.Common;
using FilmMaker.Application.Features.Notifications.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.ManagementRequests.Respond;

public enum ManagementRequestDecision
{
    Accept,
    Reject
}

/// <summary>The location owner approves or rejects a pending request to manage one of their locations.</summary>
public sealed class RespondToManagementRequestUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public RespondToManagementRequestUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<OwnerManagementRequestResponse>> ExecuteAsync(
        long id,
        ManagementRequestDecision decision,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<OwnerManagementRequestResponse>.Failure(ownerResult.Errors.ToArray());
        }

        var ownerId = ownerResult.Value!.Id;

        var assignment = await _context.LocationManagementAssignments
            .Include(assignment => assignment.Location)
            .FirstOrDefaultAsync(
                assignment => assignment.Id == id && assignment.Location.LocationOwnerId == ownerId,
                cancellationToken);

        if (assignment is null)
        {
            return ApplicationResult<OwnerManagementRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Management request was not found."));
        }

        if (!string.Equals(assignment.Status, LocationManagementStatuses.Pending, StringComparison.Ordinal))
        {
            return ApplicationResult<OwnerManagementRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This management request has already been reviewed."));
        }

        var accepted = decision == ManagementRequestDecision.Accept;

        if (accepted && !assignment.Location.IsActive)
        {
            return ApplicationResult<OwnerManagementRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This location is no longer available."));
        }

        var currentUserId = _currentUserService.UserId;
        var now = DateTime.UtcNow;

        assignment.UpdatedAt = now;
        assignment.UpdatedBy = currentUserId;

        if (accepted)
        {
            assignment.Status = LocationManagementStatuses.Accepted;
            assignment.ApprovedAt = now;
            assignment.ApprovedByOwnerId = ownerId;
        }
        else
        {
            assignment.Status = LocationManagementStatuses.Rejected;
            assignment.RejectedAt = now;
        }

        var managerUserId = await _context.LocationManagerProfiles
            .Where(manager => manager.Id == assignment.LocationManagerId)
            .Select(manager => manager.UserId)
            .FirstAsync(cancellationToken);

        NotificationWriter.Add(
            _context,
            managerUserId,
            accepted ? NotificationTypes.LocationManagementRequestAccepted : NotificationTypes.LocationManagementRequestRejected,
            accepted ? "Management request accepted" : "Management request rejected",
            accepted
                ? "The location owner approved your management request."
                : "The location owner rejected your management request.",
            NotificationRelatedEntityTypes.LocationManagementAssignment,
            assignment.Id,
            currentUserId);

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.LocationManagementAssignments
            .AsNoTracking()
            .Where(saved => saved.Id == assignment.Id)
            .Select(OwnerManagementRequestProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<OwnerManagementRequestResponse>.Success(response);
    }
}

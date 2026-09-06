using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationOwner.VisitRequests.Common;
using FilmMaker.Application.Features.Notifications.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.ManagedLocations.VisitRequests.Respond;

public enum ManagedVisitRequestDecision
{
    Accept,
    Reject
}

/// <summary>
/// A manager with an accepted <c>LocationManagementAssignment</c> for a location responds to a
/// visit request on that location, on the owner's behalf. Mirrors
/// <c>LocationOwner.RespondToVisitRequestUseCase</c>; only the authorization source differs.
/// </summary>
public sealed class RespondToManagedVisitRequestUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public RespondToManagedVisitRequestUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<OwnerVisitRequestResponse>> ExecuteAsync(
        long locationId,
        long id,
        ManagedVisitRequestDecision decision,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<OwnerVisitRequestResponse>.Failure(managerResult.Errors.ToArray());
        }

        var assignmentResult = await AcceptedLocationManagementAssignment.LoadForManagerAsync(
            _context, managerResult.Value!.Id, locationId, cancellationToken);

        if (!assignmentResult.IsSuccess)
        {
            return ApplicationResult<OwnerVisitRequestResponse>.Failure(assignmentResult.Errors.ToArray());
        }

        var visitRequest = await _context.VisitRequests
            .FirstOrDefaultAsync(
                request => request.Id == id && request.LocationId == locationId,
                cancellationToken);

        if (visitRequest is null)
        {
            return ApplicationResult<OwnerVisitRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Visit request was not found."));
        }

        if (!string.Equals(visitRequest.Status, VisitRequestStatuses.Pending, StringComparison.Ordinal))
        {
            return ApplicationResult<OwnerVisitRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This visit request has already been reviewed."));
        }

        var currentUserId = _currentUserService.UserId;
        var accepted = decision == ManagedVisitRequestDecision.Accept;

        visitRequest.Status = accepted ? VisitRequestStatuses.Accepted : VisitRequestStatuses.Rejected;
        visitRequest.UpdatedAt = DateTime.UtcNow;
        visitRequest.UpdatedBy = currentUserId;

        NotificationWriter.Add(
            _context,
            visitRequest.RequestedByUserId,
            accepted ? NotificationTypes.VisitRequestAccepted : NotificationTypes.VisitRequestRejected,
            accepted ? "Visit request accepted" : "Visit request rejected",
            accepted
                ? "The location manager accepted your visit request."
                : "The location manager rejected your visit request.",
            NotificationRelatedEntityTypes.VisitRequest,
            visitRequest.Id,
            currentUserId);

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.VisitRequests
            .AsNoTracking()
            .Where(saved => saved.Id == visitRequest.Id)
            .Select(OwnerVisitRequestProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<OwnerVisitRequestResponse>.Success(response);
    }
}

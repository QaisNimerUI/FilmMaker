using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.VisitRequests.Common;
using FilmMaker.Application.Features.Notifications.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.VisitRequests.Respond;

public enum VisitRequestDecision
{
    Accept,
    Reject
}

public sealed class RespondToVisitRequestUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public RespondToVisitRequestUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<OwnerVisitRequestResponse>> ExecuteAsync(
        long id,
        VisitRequestDecision decision,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<OwnerVisitRequestResponse>.Failure(ownerResult.Errors.ToArray());
        }

        var ownerId = ownerResult.Value!.Id;

        var visitRequest = await _context.VisitRequests
            .FirstOrDefaultAsync(
                request => request.Id == id && request.Location.LocationOwnerId == ownerId,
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

        var accepted = decision == VisitRequestDecision.Accept;

        if (accepted)
        {
            var locationIsActive = await _context.Locations
                .Where(location => location.Id == visitRequest.LocationId)
                .Select(location => location.IsActive)
                .FirstAsync(cancellationToken);

            if (!locationIsActive)
            {
                return ApplicationResult<OwnerVisitRequestResponse>.Failure(
                    new ApplicationError(ApplicationErrorType.Conflict, "This location is no longer available."));
            }
        }

        var currentUserId = _currentUserService.UserId;

        visitRequest.Status = accepted ? VisitRequestStatuses.Accepted : VisitRequestStatuses.Rejected;
        visitRequest.UpdatedAt = DateTime.UtcNow;
        visitRequest.UpdatedBy = currentUserId;

        NotificationWriter.Add(
            _context,
            visitRequest.RequestedByUserId,
            accepted ? NotificationTypes.VisitRequestAccepted : NotificationTypes.VisitRequestRejected,
            accepted ? "Visit request accepted" : "Visit request rejected",
            accepted
                ? "The location owner accepted your visit request."
                : "The location owner rejected your visit request.",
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

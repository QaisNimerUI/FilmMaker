using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.Notifications.Common;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.VisitRequests.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.VisitRequests.Create;

public sealed record CreateVisitRequestForProjectRequest(
    long LocationId,
    DateTime RequestedDate,
    string? RequestDetails);

/// <summary>
/// A location manager creates a visit request on behalf of a project they are assigned to.
/// Mirrors the production-company use case, stamped with the assignment id and the manager's user.
/// </summary>
public sealed class CreateVisitRequestForProjectUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateVisitRequestForProjectUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<VisitRequestResponse>> ExecuteAsync(
        long projectId,
        CreateVisitRequestForProjectRequest request,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<VisitRequestResponse>.Failure(managerResult.Errors.ToArray());
        }

        var assignmentResult = await AcceptedProjectAssignment.LoadForManagerAsync(
            _context, managerResult.Value!.Id, projectId, cancellationToken);

        if (!assignmentResult.IsSuccess)
        {
            return ApplicationResult<VisitRequestResponse>.Failure(assignmentResult.Errors.ToArray());
        }

        var assignment = assignmentResult.Value!;
        var currentUserId = _currentUserService.UserId;

        var validationError = RequestValidation.NotInPast(request.RequestedDate, "requestedDate");
        if (validationError is not null)
        {
            return ApplicationResult<VisitRequestResponse>.Failure(validationError);
        }

        var location = await PublicLocation.ResolveAsync(_context, request.LocationId, cancellationToken);
        if (location is null)
        {
            return ApplicationResult<VisitRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Location was not found, is inactive, or is not public.", "locationId"));
        }

        var hasPendingDuplicate = await _context.VisitRequests
            .AnyAsync(
                existing => existing.ProjectId == projectId
                    && existing.LocationId == request.LocationId
                    && existing.IsActive
                    && existing.Status == VisitRequestStatuses.Pending,
                cancellationToken);

        if (hasPendingDuplicate)
        {
            return ApplicationResult<VisitRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This project already has a pending visit request for this location."));
        }

        var visitRequest = new VisitRequest
        {
            ProjectId = projectId,
            ProductionCompanyId = assignment.ProductionCompanyId,
            LocationId = request.LocationId,
            RequestedByUserId = currentUserId,
            ProjectAssignmentId = assignment.AssignmentId,
            RecipientUserId = location.OwnerUserId,
            RequestedDate = request.RequestedDate,
            RequestDetails = RequestValidation.NormalizeOptionalText(request.RequestDetails),
            Status = VisitRequestStatuses.Pending,
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.VisitRequests.Add(visitRequest);
        await _context.SaveChangesAsync(cancellationToken);

        NotificationWriter.Add(
            _context,
            location.OwnerUserId,
            NotificationTypes.VisitRequestCreated,
            "New visit request",
            $"A location manager requested to visit \"{location.Name}\".",
            NotificationRelatedEntityTypes.VisitRequest,
            visitRequest.Id,
            currentUserId);

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.VisitRequests
            .AsNoTracking()
            .Where(saved => saved.Id == visitRequest.Id)
            .Select(VisitRequestProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<VisitRequestResponse>.Success(response);
    }
}

using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.Notifications.Common;
using FilmMaker.Application.Features.ProductionCompany.BookingRequests.Common;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.BookingRequests.Create;

public sealed record CreateBookingRequestForProjectRequest(
    long LocationId,
    DateOnly StartDate,
    DateOnly EndDate,
    string? RequestDetails);

/// <summary>
/// A location manager creates a booking request on behalf of a project they are assigned to.
/// Mirrors the production-company use case, but the request is stamped with the assignment id and
/// the manager's own user id.
/// </summary>
public sealed class CreateBookingRequestForProjectUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateBookingRequestForProjectUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<BookingRequestResponse>> ExecuteAsync(
        long projectId,
        CreateBookingRequestForProjectRequest request,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<BookingRequestResponse>.Failure(managerResult.Errors.ToArray());
        }

        var assignmentResult = await AcceptedProjectAssignment.LoadForManagerAsync(
            _context, managerResult.Value!.Id, projectId, cancellationToken);

        if (!assignmentResult.IsSuccess)
        {
            return ApplicationResult<BookingRequestResponse>.Failure(assignmentResult.Errors.ToArray());
        }

        var assignment = assignmentResult.Value!;
        var currentUserId = _currentUserService.UserId;

        var validationError = RequestValidation.DateRange(request.StartDate, request.EndDate)
            ?? RequestValidation.NotInPast(request.StartDate, "startDate");

        if (validationError is not null)
        {
            return ApplicationResult<BookingRequestResponse>.Failure(validationError);
        }

        var location = await PublicLocation.ResolveAsync(_context, request.LocationId, cancellationToken);
        if (location is null)
        {
            return ApplicationResult<BookingRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Location was not found, is inactive, or is not public.", "locationId"));
        }

        var hasPendingDuplicate = await _context.BookingRequests
            .AnyAsync(
                existing => existing.ProjectId == projectId
                    && existing.LocationId == request.LocationId
                    && existing.IsActive
                    && existing.Status == BookingRequestStatuses.Pending,
                cancellationToken);

        if (hasPendingDuplicate)
        {
            return ApplicationResult<BookingRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This project already has a pending booking request for this location."));
        }

        var bookingRequest = new BookingRequest
        {
            ProjectId = projectId,
            ProductionCompanyId = assignment.ProductionCompanyId,
            LocationId = request.LocationId,
            RequestedByUserId = currentUserId,
            ProjectAssignmentId = assignment.AssignmentId,
            RecipientUserId = location.OwnerUserId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            RequestDetails = RequestValidation.NormalizeOptionalText(request.RequestDetails),
            Status = BookingRequestStatuses.Pending,
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.BookingRequests.Add(bookingRequest);
        await _context.SaveChangesAsync(cancellationToken);

        NotificationWriter.Add(
            _context,
            location.OwnerUserId,
            NotificationTypes.BookingRequestCreated,
            "New booking request",
            $"A location manager requested to book \"{location.Name}\".",
            NotificationRelatedEntityTypes.BookingRequest,
            bookingRequest.Id,
            currentUserId);

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.BookingRequests
            .AsNoTracking()
            .Where(saved => saved.Id == bookingRequest.Id)
            .Select(BookingRequestProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<BookingRequestResponse>.Success(response);
    }
}

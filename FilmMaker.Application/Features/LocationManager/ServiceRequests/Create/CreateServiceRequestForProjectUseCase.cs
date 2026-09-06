using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.ServiceRequests.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.ServiceRequests.Create;

public sealed record CreateServiceRequestForProjectRequest(
    long LocationId,
    long ServiceTypeId,
    string? RequestDetails,
    DateOnly? StartDate,
    DateOnly? EndDate);

/// <summary>
/// A location manager creates a service request on behalf of a project they are assigned to.
/// Mirrors the production-company use case; also stamps the assignment id and the manager profile
/// id (<see cref="ServiceRequest.AssignedLocationManagerId"/>). No notification - no provider is
/// targeted at this stage (that is Phase 8).
/// </summary>
public sealed class CreateServiceRequestForProjectUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateServiceRequestForProjectUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ServiceRequestResponse>> ExecuteAsync(
        long projectId,
        CreateServiceRequestForProjectRequest request,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<ServiceRequestResponse>.Failure(managerResult.Errors.ToArray());
        }

        var managerId = managerResult.Value!.Id;

        var assignmentResult = await AcceptedProjectAssignment.LoadForManagerAsync(
            _context, managerId, projectId, cancellationToken);

        if (!assignmentResult.IsSuccess)
        {
            return ApplicationResult<ServiceRequestResponse>.Failure(assignmentResult.Errors.ToArray());
        }

        var assignment = assignmentResult.Value!;
        var currentUserId = _currentUserService.UserId;

        var dateError = ValidateDates(request.StartDate, request.EndDate);
        if (dateError is not null)
        {
            return ApplicationResult<ServiceRequestResponse>.Failure(dateError);
        }

        var serviceTypeExists = await _context.ServiceTypes
            .AnyAsync(type => type.Id == request.ServiceTypeId && type.IsActive, cancellationToken);

        if (!serviceTypeExists)
        {
            return ApplicationResult<ServiceRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Service type was not found or is inactive.", "serviceTypeId"));
        }

        var locationIsActive = await _context.Locations
            .AnyAsync(location => location.Id == request.LocationId && location.IsActive, cancellationToken);

        if (!locationIsActive)
        {
            return ApplicationResult<ServiceRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Location was not found or is inactive.", "locationId"));
        }

        var hasAcceptedBooking = await _context.BookingRequests
            .AnyAsync(
                booking => booking.ProjectId == projectId
                    && booking.LocationId == request.LocationId
                    && booking.IsActive
                    && booking.Status == BookingRequestStatuses.Accepted,
                cancellationToken);

        if (!hasAcceptedBooking)
        {
            return ApplicationResult<ServiceRequestResponse>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    "This location does not have an accepted booking for this project. Get the booking accepted first.",
                    "locationId"));
        }

        var activeDuplicateDateRanges = await _context.ServiceRequests
            .Where(existing => existing.ProjectId == projectId
                && existing.LocationId == request.LocationId
                && existing.ServiceTypeId == request.ServiceTypeId
                && existing.IsActive)
            .Select(existing => new { existing.StartDate, existing.EndDate })
            .ToListAsync(cancellationToken);

        var hasActiveDuplicate = activeDuplicateDateRanges.Any(existing => RequestValidation.DateRangesConflict(
            existing.StartDate, existing.EndDate, request.StartDate, request.EndDate));

        if (hasActiveDuplicate)
        {
            return ApplicationResult<ServiceRequestResponse>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Conflict,
                    "This project already has an active service request for this service type at this location."));
        }

        var serviceRequest = new ServiceRequest
        {
            ProjectId = projectId,
            ProductionCompanyId = assignment.ProductionCompanyId,
            LocationId = request.LocationId,
            ServiceTypeId = request.ServiceTypeId,
            RequestedByUserId = currentUserId,
            ProjectAssignmentId = assignment.AssignmentId,
            AssignedLocationManagerId = managerId,
            RequestDetails = RequestValidation.NormalizeOptionalText(request.RequestDetails),
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.ServiceRequests.Add(serviceRequest);
        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.ServiceRequests
            .AsNoTracking()
            .Where(saved => saved.Id == serviceRequest.Id)
            .Select(ServiceRequestProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ServiceRequestResponse>.Success(response);
    }

    private static ApplicationError? ValidateDates(DateOnly? startDate, DateOnly? endDate)
    {
        if (startDate is not null && endDate is not null)
        {
            var rangeError = RequestValidation.DateRange(startDate.Value, endDate.Value);
            if (rangeError is not null)
            {
                return rangeError;
            }
        }

        if (startDate is not null)
        {
            return RequestValidation.NotInPast(startDate.Value, "startDate");
        }

        if (endDate is not null)
        {
            return RequestValidation.NotInPast(endDate.Value, "endDate");
        }

        return null;
    }
}

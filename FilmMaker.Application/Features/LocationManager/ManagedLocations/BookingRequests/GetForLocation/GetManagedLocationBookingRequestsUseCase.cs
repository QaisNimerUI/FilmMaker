using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationOwner.BookingRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.ManagedLocations.BookingRequests.GetForLocation;

/// <summary>Every booking request for a location the current manager is accepted to manage, newest first.</summary>
public sealed class GetManagedLocationBookingRequestsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetManagedLocationBookingRequestsUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<OwnerBookingRequestSummaryResponse>>> ExecuteAsync(
        long locationId,
        string? status,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<OwnerBookingRequestSummaryResponse>>.Failure(managerResult.Errors.ToArray());
        }

        if (status is not null && !BookingRequestStatuses.IsKnown(status))
        {
            return ApplicationResult<IReadOnlyList<OwnerBookingRequestSummaryResponse>>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    $"Status must be one of: {string.Join(", ", BookingRequestStatuses.All)}.",
                    "status"));
        }

        var assignmentResult = await AcceptedLocationManagementAssignment.LoadForManagerAsync(
            _context, managerResult.Value!.Id, locationId, cancellationToken);

        if (!assignmentResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<OwnerBookingRequestSummaryResponse>>.Failure(assignmentResult.Errors.ToArray());
        }

        var query = _context.BookingRequests
            .AsNoTracking()
            .Where(request => request.LocationId == locationId && request.IsActive);

        if (status is not null)
        {
            query = query.Where(request => request.Status == status);
        }

        var requests = await query
            .OrderByDescending(request => request.CreatedAt)
            .Select(OwnerBookingRequestProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<OwnerBookingRequestSummaryResponse>>.Success(requests);
    }
}

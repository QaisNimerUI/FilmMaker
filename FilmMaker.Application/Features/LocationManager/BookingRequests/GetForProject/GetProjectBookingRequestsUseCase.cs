using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.ProductionCompany.BookingRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.BookingRequests.GetForProject;

/// <summary>
/// All active booking requests for a project the current manager is assigned to, whoever created
/// them. The manager operates the project, so they get full visibility.
/// </summary>
public sealed class GetProjectBookingRequestsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetProjectBookingRequestsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<BookingRequestSummaryResponse>>> ExecuteAsync(
        long projectId,
        string? status,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<BookingRequestSummaryResponse>>.Failure(managerResult.Errors.ToArray());
        }

        if (status is not null && !BookingRequestStatuses.IsKnown(status))
        {
            return ApplicationResult<IReadOnlyList<BookingRequestSummaryResponse>>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    $"Status must be one of: {string.Join(", ", BookingRequestStatuses.All)}.",
                    "status"));
        }

        var assignmentResult = await AcceptedProjectAssignment.LoadForManagerAsync(
            _context, managerResult.Value!.Id, projectId, cancellationToken);

        if (!assignmentResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<BookingRequestSummaryResponse>>.Failure(assignmentResult.Errors.ToArray());
        }

        var query = _context.BookingRequests
            .AsNoTracking()
            .Where(request => request.ProjectId == projectId && request.IsActive);

        if (status is not null)
        {
            query = query.Where(request => request.Status == status);
        }

        var requests = await query
            .OrderByDescending(request => request.CreatedAt)
            .Select(BookingRequestProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<BookingRequestSummaryResponse>>.Success(requests);
    }
}

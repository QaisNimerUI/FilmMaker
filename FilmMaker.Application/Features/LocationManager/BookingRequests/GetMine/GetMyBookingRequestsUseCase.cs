using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.ProductionCompany.BookingRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.BookingRequests.GetMine;

/// <summary>
/// Booking requests the current manager personally sent, across every project they work on.
/// </summary>
public sealed class GetMyBookingRequestsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyBookingRequestsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<BookingRequestSummaryResponse>>> ExecuteAsync(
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

        var currentUserId = _currentUserService.UserId;

        var query = _context.BookingRequests
            .AsNoTracking()
            .Where(request => request.RequestedByUserId == currentUserId && request.IsActive);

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

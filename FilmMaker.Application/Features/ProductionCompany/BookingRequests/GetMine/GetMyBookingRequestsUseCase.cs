using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ProductionCompany.BookingRequests.Common;
using FilmMaker.Application.Features.ProductionCompany.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.BookingRequests.GetMine;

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
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<BookingRequestSummaryResponse>>.Failure(companyResult.Errors.ToArray());
        }

        if (status is not null && !BookingRequestStatuses.IsKnown(status))
        {
            return ApplicationResult<IReadOnlyList<BookingRequestSummaryResponse>>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    $"Status must be one of: {string.Join(", ", BookingRequestStatuses.All)}.",
                    "status"));
        }

        var companyId = companyResult.Value!.Id;

        var query = _context.BookingRequests
            .AsNoTracking()
            .Where(request => request.ProductionCompanyId == companyId && request.IsActive);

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

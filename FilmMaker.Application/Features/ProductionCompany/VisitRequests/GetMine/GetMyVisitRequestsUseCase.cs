using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.VisitRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.VisitRequests.GetMine;

public sealed class GetMyVisitRequestsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyVisitRequestsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<VisitRequestSummaryResponse>>> ExecuteAsync(
        string? status,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<VisitRequestSummaryResponse>>.Failure(companyResult.Errors.ToArray());
        }

        if (status is not null && !VisitRequestStatuses.IsKnown(status))
        {
            return ApplicationResult<IReadOnlyList<VisitRequestSummaryResponse>>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    $"Status must be one of: {string.Join(", ", VisitRequestStatuses.All)}.",
                    "status"));
        }

        var companyId = companyResult.Value!.Id;

        var query = _context.VisitRequests
            .AsNoTracking()
            .Where(request => request.ProductionCompanyId == companyId && request.IsActive);

        if (status is not null)
        {
            query = query.Where(request => request.Status == status);
        }

        var requests = await query
            .OrderByDescending(request => request.CreatedAt)
            .Select(VisitRequestProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<VisitRequestSummaryResponse>>.Success(requests);
    }
}

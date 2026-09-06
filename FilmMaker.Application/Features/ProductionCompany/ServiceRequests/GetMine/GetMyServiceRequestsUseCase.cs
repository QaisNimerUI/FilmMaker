using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.ServiceRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.ServiceRequests.GetMine;

public sealed class GetMyServiceRequestsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyServiceRequestsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<ServiceRequestSummaryResponse>>> ExecuteAsync(
        long? projectId,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<ServiceRequestSummaryResponse>>.Failure(companyResult.Errors.ToArray());
        }

        var companyId = companyResult.Value!.Id;

        var query = _context.ServiceRequests
            .AsNoTracking()
            .Where(request => request.ProductionCompanyId == companyId && request.IsActive);

        if (projectId is not null)
        {
            query = query.Where(request => request.ProjectId == projectId);
        }

        var requests = await query
            .OrderByDescending(request => request.CreatedAt)
            .Select(ServiceRequestProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<ServiceRequestSummaryResponse>>.Success(requests);
    }
}

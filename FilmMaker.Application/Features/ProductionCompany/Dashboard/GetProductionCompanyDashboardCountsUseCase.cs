using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ProductionCompany.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.Dashboard;

public sealed class GetProductionCompanyDashboardCountsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetProductionCompanyDashboardCountsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ProductionCompanyDashboardCountsResponse>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<ProductionCompanyDashboardCountsResponse>.Failure(companyResult.Errors.ToArray());
        }

        var companyId = companyResult.Value!.Id;

        var bookedSites = await _context.BookingRequests
            .Where(request => request.ProductionCompanyId == companyId
                && request.IsActive
                && (request.Status == BookingRequestStatuses.Accepted
                    || request.Status == BookingRequestStatuses.Completed))
            .Select(request => request.LocationId)
            .Distinct()
            .CountAsync(cancellationToken);

        var pendingBookingSites = await _context.BookingRequests
            .Where(request => request.ProductionCompanyId == companyId
                && request.IsActive
                && request.Status == BookingRequestStatuses.Pending)
            .Select(request => request.LocationId)
            .Distinct()
            .CountAsync(cancellationToken);

        var rejectedBookingSites = await _context.BookingRequests
            .Where(request => request.ProductionCompanyId == companyId
                && request.IsActive
                && request.Status == BookingRequestStatuses.Rejected)
            .Select(request => request.LocationId)
            .Distinct()
            .CountAsync(cancellationToken);

        var visitedSites = await _context.VisitRequests
            .Where(request => request.ProductionCompanyId == companyId
                && request.IsActive
                && request.Status == VisitRequestStatuses.Accepted)
            .Select(request => request.LocationId)
            .Distinct()
            .CountAsync(cancellationToken);

        var projects = await _context.Projects
            .CountAsync(project => project.ProductionCompanyId == companyId && project.IsActive, cancellationToken);

        return ApplicationResult<ProductionCompanyDashboardCountsResponse>.Success(
            new ProductionCompanyDashboardCountsResponse(
                bookedSites,
                visitedSites,
                pendingBookingSites,
                rejectedBookingSites,
                projects));
    }
}

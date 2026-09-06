using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ServiceProvider.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProvider.Dashboard;

public sealed record ServiceProviderDashboardCountsResponse(
    int ActiveServices,
    int PendingRequests,
    int AcceptedRequests,
    int Bookings);

public sealed class GetServiceProviderDashboardCountsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetServiceProviderDashboardCountsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ServiceProviderDashboardCountsResponse>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        var providerResult = await CurrentServiceProviderGuard.EnsureCurrentUserIsActiveServiceProviderAsync(
            _context, _currentUserService, cancellationToken);

        if (!providerResult.IsSuccess)
        {
            return ApplicationResult<ServiceProviderDashboardCountsResponse>.Failure(providerResult.Errors.ToArray());
        }

        var providerId = providerResult.Value!.Id;

        var activeServices = await _context.Services
            .CountAsync(service => service.ServiceProviderId == providerId && service.IsActive, cancellationToken);

        var pendingRequests = await _context.ServiceProviderRequests
            .CountAsync(
                request => request.ServiceProviderId == providerId
                    && request.IsActive
                    && request.Status == ServiceProviderRequestStatuses.Pending,
                cancellationToken);

        var acceptedRequests = await _context.ServiceProviderRequests
            .CountAsync(
                request => request.ServiceProviderId == providerId
                    && request.IsActive
                    && request.Status == ServiceProviderRequestStatuses.Accepted,
                cancellationToken);

        var bookings = await _context.ServiceBookings
            .CountAsync(booking => booking.ServiceProviderId == providerId && booking.IsActive, cancellationToken);

        return ApplicationResult<ServiceProviderDashboardCountsResponse>.Success(
            new ServiceProviderDashboardCountsResponse(activeServices, pendingRequests, acceptedRequests, bookings));
    }
}

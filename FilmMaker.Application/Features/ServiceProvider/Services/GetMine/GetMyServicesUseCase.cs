using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ServiceProvider.Common;
using FilmMaker.Application.Features.ServiceProvider.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProvider.Services.GetMine;

/// <summary>Every active service in the current provider's catalog, newest first.</summary>
public sealed class GetMyServicesUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyServicesUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<ServiceSummaryResponse>>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        var providerResult = await CurrentServiceProviderGuard.EnsureCurrentUserIsActiveServiceProviderAsync(
            _context, _currentUserService, cancellationToken);

        if (!providerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<ServiceSummaryResponse>>.Failure(providerResult.Errors.ToArray());
        }

        var services = await _context.Services
            .AsNoTracking()
            .Where(service => service.ServiceProviderId == providerResult.Value!.Id && service.IsActive)
            .OrderByDescending(service => service.CreatedAt)
            .Select(ServiceProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<ServiceSummaryResponse>>.Success(services);
    }
}

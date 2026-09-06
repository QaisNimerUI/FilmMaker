using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ServiceProvider.Common;
using FilmMaker.Application.Features.ServiceProviderRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProviderRequests.GetIncomingById;

/// <summary>Full detail (with project / location / company context) of one request addressed to the provider.</summary>
public sealed class GetIncomingServiceProviderRequestByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetIncomingServiceProviderRequestByIdUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ServiceProviderRequestResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var providerResult = await CurrentServiceProviderGuard.EnsureCurrentUserIsActiveServiceProviderAsync(
            _context, _currentUserService, cancellationToken);

        if (!providerResult.IsSuccess)
        {
            return ApplicationResult<ServiceProviderRequestResponse>.Failure(providerResult.Errors.ToArray());
        }

        var request = await _context.ServiceProviderRequests
            .AsNoTracking()
            .Where(request => request.Id == id && request.ServiceProviderId == providerResult.Value!.Id)
            .Select(ServiceProviderRequestProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        if (request is null)
        {
            return ApplicationResult<ServiceProviderRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Provider request was not found."));
        }

        return ApplicationResult<ServiceProviderRequestResponse>.Success(request);
    }
}

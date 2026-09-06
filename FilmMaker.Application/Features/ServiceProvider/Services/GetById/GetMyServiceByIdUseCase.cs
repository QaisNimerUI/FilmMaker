using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ServiceProvider.Common;
using FilmMaker.Application.Features.ServiceProvider.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProvider.Services.GetById;

/// <summary>Full detail (images included) of one active service owned by the current provider.</summary>
public sealed class GetMyServiceByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyServiceByIdUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ServiceResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var providerResult = await CurrentServiceProviderGuard.EnsureCurrentUserIsActiveServiceProviderAsync(
            _context, _currentUserService, cancellationToken);

        if (!providerResult.IsSuccess)
        {
            return ApplicationResult<ServiceResponse>.Failure(providerResult.Errors.ToArray());
        }

        var service = await _context.Services
            .AsNoTracking()
            .Where(service => service.Id == id
                && service.ServiceProviderId == providerResult.Value!.Id
                && service.IsActive)
            .Select(ServiceProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        if (service is null)
        {
            return ApplicationResult<ServiceResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Service was not found."));
        }

        return ApplicationResult<ServiceResponse>.Success(service);
    }
}

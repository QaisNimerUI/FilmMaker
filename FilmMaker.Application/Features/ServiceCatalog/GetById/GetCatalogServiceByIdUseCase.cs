using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ServiceCatalog.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceCatalog.GetById;

/// <summary>Buyer-facing detail of one catalog service: the service, its images, and public provider info.</summary>
public sealed class GetCatalogServiceByIdUseCase
{
    private readonly IFilmMakerDbContext _context;

    public GetCatalogServiceByIdUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<ServiceCatalogDetailResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var service = await _context.Services
            .AsNoTracking()
            .Where(service => service.Id == id && service.IsActive && service.ServiceProvider.IsActive)
            .Select(ServiceCatalogProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        if (service is null)
        {
            return ApplicationResult<ServiceCatalogDetailResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Service was not found."));
        }

        return ApplicationResult<ServiceCatalogDetailResponse>.Success(service);
    }
}

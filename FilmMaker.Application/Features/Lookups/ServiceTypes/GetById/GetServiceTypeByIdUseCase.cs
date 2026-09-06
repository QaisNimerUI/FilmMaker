using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Features.Lookups.ServiceTypes.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.ServiceTypes.GetById;

public sealed class GetServiceTypeByIdUseCase
{
    private readonly IFilmMakerDbContext _context;

    public GetServiceTypeByIdUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceTypeResponse?> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        return await _context.ServiceTypes
            .AsNoTracking()
            .Where(serviceType => serviceType.Id == id && serviceType.IsActive)
            .Select(serviceType => new ServiceTypeResponse(
                serviceType.Id,
                serviceType.Name,
                serviceType.Description,
                serviceType.IsActive,
                serviceType.CreatedAt,
                serviceType.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken);
    }
}

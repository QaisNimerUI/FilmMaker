using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Features.Lookups.ServiceTypes.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.ServiceTypes.GetAll;

public sealed class GetServiceTypesUseCase
{
    private readonly IFilmMakerDbContext _context;

    public GetServiceTypesUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ServiceTypeResponse>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        return await _context.ServiceTypes
            .AsNoTracking()
            .Where(serviceType => serviceType.IsActive)
            .OrderBy(serviceType => serviceType.Name)
            .Select(serviceType => new ServiceTypeResponse(
                serviceType.Id,
                serviceType.Name,
                serviceType.Description,
                serviceType.IsActive,
                serviceType.CreatedAt,
                serviceType.UpdatedAt))
            .ToListAsync(cancellationToken);
    }
}

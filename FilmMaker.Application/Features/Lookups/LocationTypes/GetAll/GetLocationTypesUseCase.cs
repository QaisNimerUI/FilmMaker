using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Features.Lookups.LocationTypes.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.LocationTypes.GetAll;

public sealed class GetLocationTypesUseCase
{
    private readonly IFilmMakerDbContext _context;

    public GetLocationTypesUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<LocationTypeResponse>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        return await _context.LocationTypes
            .AsNoTracking()
            .Where(locationType => locationType.IsActive)
            .OrderBy(locationType => locationType.Name)
            .Select(locationType => new LocationTypeResponse(
                locationType.Id,
                locationType.Name,
                locationType.Description,
                locationType.IsActive,
                locationType.CreatedAt,
                locationType.UpdatedAt))
            .ToListAsync(cancellationToken);
    }
}

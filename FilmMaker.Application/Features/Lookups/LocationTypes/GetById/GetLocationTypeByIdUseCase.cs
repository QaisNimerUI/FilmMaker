using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Features.Lookups.LocationTypes.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.LocationTypes.GetById;

public sealed class GetLocationTypeByIdUseCase
{
    private readonly IFilmMakerDbContext _context;

    public GetLocationTypeByIdUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<LocationTypeResponse?> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        return await _context.LocationTypes
            .AsNoTracking()
            .Where(locationType => locationType.Id == id && locationType.IsActive)
            .Select(locationType => new LocationTypeResponse(
                locationType.Id,
                locationType.Name,
                locationType.Description,
                locationType.IsActive,
                locationType.CreatedAt,
                locationType.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken);
    }
}

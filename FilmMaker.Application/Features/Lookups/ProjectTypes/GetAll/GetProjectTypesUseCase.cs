using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Features.Lookups.ProjectTypes.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.ProjectTypes.GetAll;

public sealed class GetProjectTypesUseCase
{
    private readonly IFilmMakerDbContext _context;

    public GetProjectTypesUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ProjectTypeResponse>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        return await _context.ProjectTypes
            .AsNoTracking()
            .Where(projectType => projectType.IsActive)
            .OrderBy(projectType => projectType.Name)
            .Select(projectType => new ProjectTypeResponse(
                projectType.Id,
                projectType.Name,
                projectType.Description,
                projectType.IsActive,
                projectType.CreatedAt,
                projectType.UpdatedAt))
            .ToListAsync(cancellationToken);
    }
}

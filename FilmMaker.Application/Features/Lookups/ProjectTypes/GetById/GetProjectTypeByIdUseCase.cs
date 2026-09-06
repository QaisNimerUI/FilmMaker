using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Features.Lookups.ProjectTypes.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.ProjectTypes.GetById;

public sealed class GetProjectTypeByIdUseCase
{
    private readonly IFilmMakerDbContext _context;

    public GetProjectTypeByIdUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ProjectTypeResponse?> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        return await _context.ProjectTypes
            .AsNoTracking()
            .Where(projectType => projectType.Id == id && projectType.IsActive)
            .Select(projectType => new ProjectTypeResponse(
                projectType.Id,
                projectType.Name,
                projectType.Description,
                projectType.IsActive,
                projectType.CreatedAt,
                projectType.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken);
    }
}

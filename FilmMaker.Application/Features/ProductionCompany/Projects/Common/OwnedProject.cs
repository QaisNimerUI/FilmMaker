using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.Projects.Common;

internal static class OwnedProject
{
    /// <summary>
    /// Loads a tracked <see cref="Project"/> by id and confirms it belongs to
    /// <paramref name="productionCompanyId"/>. A missing project and one owned by another company
    /// both return the same <c>NotFound</c>, so ownership is never disclosed. The <c>IsActive</c>
    /// state is not filtered - the caller decides whether an archived project is acceptable.
    /// </summary>
    public static async Task<ApplicationResult<Project>> LoadAsync(
        IFilmMakerDbContext context,
        long projectId,
        long productionCompanyId,
        CancellationToken cancellationToken)
    {
        var project = await context.Projects
            .FirstOrDefaultAsync(project => project.Id == projectId, cancellationToken);

        if (project is null || project.ProductionCompanyId != productionCompanyId)
        {
            return ApplicationResult<Project>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Project was not found."));
        }

        return ApplicationResult<Project>.Success(project);
    }
}

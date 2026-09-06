using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Common;

internal static class OwnedAssignment
{
    /// <summary>
    /// Loads a tracked <see cref="ProjectLocationManagerAssignment"/> that was created by
    /// <paramref name="productionCompanyId"/>. A missing assignment and one from another company both
    /// return the same <c>NotFound</c>.
    /// </summary>
    public static async Task<ApplicationResult<ProjectLocationManagerAssignment>> LoadAsync(
        IFilmMakerDbContext context,
        long assignmentId,
        long productionCompanyId,
        CancellationToken cancellationToken)
    {
        var assignment = await context.ProjectLocationManagerAssignments
            .FirstOrDefaultAsync(assignment => assignment.Id == assignmentId, cancellationToken);

        if (assignment is null || assignment.AssignedByProductionCompanyId != productionCompanyId)
        {
            return ApplicationResult<ProjectLocationManagerAssignment>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Assignment was not found."));
        }

        return ApplicationResult<ProjectLocationManagerAssignment>.Success(assignment);
    }
}

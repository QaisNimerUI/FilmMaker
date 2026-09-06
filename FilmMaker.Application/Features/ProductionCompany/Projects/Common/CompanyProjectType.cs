using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.Projects.Common;

internal static class CompanyProjectType
{
    /// <summary>
    /// A project's type must be active and must be one of the production types the company declared
    /// on its profile (stored in <c>ProductionCompanyProductionTypes</c>). Returns the validation
    /// error, or <c>null</c> when the type is allowed.
    /// </summary>
    public static async Task<ApplicationError?> ValidateForCompanyAsync(
        IFilmMakerDbContext context,
        long productionCompanyId,
        long projectTypeId,
        CancellationToken cancellationToken)
    {
        var typeActive = await context.ProjectTypes
            .AnyAsync(projectType => projectType.Id == projectTypeId && projectType.IsActive, cancellationToken);

        if (!typeActive)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation, "Project type was not found or is inactive.", "projectTypeId");
        }

        var declaredByCompany = await context.ProductionCompanyProductionTypes
            .AnyAsync(
                link => link.ProductionCompanyId == productionCompanyId
                    && link.ProjectTypeId == projectTypeId
                    && link.IsActive,
                cancellationToken);

        if (!declaredByCompany)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "This project type is not one of your company's production types. Add it to your profile first.",
                "projectTypeId");
        }

        return null;
    }
}

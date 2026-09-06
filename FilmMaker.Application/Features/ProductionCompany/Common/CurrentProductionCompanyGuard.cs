using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.Common;

internal static class CurrentProductionCompanyGuard
{
    /// <summary>
    /// Verifies that the current JWT user is an active <see cref="UserRoles.ProductionCompany"/> that
    /// owns an active <see cref="ProductionCompanyProfile"/>, and returns that profile as a read-only
    /// (detached) snapshot. Its <see cref="ProductionCompanyProfile.Id"/> is the value stored in
    /// <see cref="Project.ProductionCompanyId"/> and the other production-company foreign keys.
    /// </summary>
    public static async Task<ApplicationResult<ProductionCompanyProfile>> EnsureCurrentUserIsActiveProductionCompanyAsync(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService,
        CancellationToken cancellationToken)
    {
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                user => user.Id == currentUserService.UserId && user.IsActive,
                cancellationToken);

        if (user is null)
        {
            return ApplicationResult<ProductionCompanyProfile>.Failure(
                new ApplicationError(ApplicationErrorType.Unauthorized, "Current user was not found or is inactive."));
        }

        if (!string.Equals(user.Role, UserRoles.ProductionCompany, StringComparison.Ordinal))
        {
            return ApplicationResult<ProductionCompanyProfile>.Failure(
                new ApplicationError(ApplicationErrorType.Forbidden, "Current user is not a production company."));
        }

        var profile = await context.ProductionCompanyProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                profile => profile.UserId == user.Id && profile.IsActive,
                cancellationToken);

        if (profile is null)
        {
            return ApplicationResult<ProductionCompanyProfile>.Failure(
                new ApplicationError(ApplicationErrorType.Forbidden, "Create your production company profile first."));
        }

        return ApplicationResult<ProductionCompanyProfile>.Success(profile);
    }
}

using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Admin.Common;

internal static class CurrentAdminGuard
{
    /// <summary>
    /// Verifies that the current JWT user is an active <see cref="UserRoles.Admin"/> that owns an
    /// active <see cref="AdminProfile"/>, and returns that profile as a read-only (detached)
    /// snapshot. Its <see cref="AdminProfile.Id"/> is what <see cref="ModerationAction.AdminId"/>
    /// stores.
    /// </summary>
    public static async Task<ApplicationResult<AdminProfile>> EnsureCurrentUserIsActiveAdminAsync(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService,
        CancellationToken cancellationToken)
    {
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == currentUserService.UserId && user.IsActive, cancellationToken);

        if (user is null)
        {
            return ApplicationResult<AdminProfile>.Failure(
                new ApplicationError(ApplicationErrorType.Unauthorized, "Current user was not found or is inactive."));
        }

        if (!string.Equals(user.Role, UserRoles.Admin, StringComparison.Ordinal))
        {
            return ApplicationResult<AdminProfile>.Failure(
                new ApplicationError(ApplicationErrorType.Forbidden, "Current user is not an admin."));
        }

        var profile = await context.AdminProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(profile => profile.UserId == user.Id && profile.IsActive, cancellationToken);

        if (profile is null)
        {
            return ApplicationResult<AdminProfile>.Failure(
                new ApplicationError(ApplicationErrorType.Forbidden, "Current admin does not have an active admin profile."));
        }

        return ApplicationResult<AdminProfile>.Success(profile);
    }
}

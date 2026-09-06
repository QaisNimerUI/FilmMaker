using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Common;

internal static class CurrentLocationManagerGuard
{
    /// <summary>
    /// Verifies that the current JWT user is an active <see cref="UserRoles.LocationManager"/> that
    /// owns an active <see cref="LocationManagerProfile"/>, and returns that profile as a read-only
    /// (detached) snapshot. Its <see cref="LocationManagerProfile.Id"/> is the value stored in
    /// <see cref="ProjectLocationManagerAssignment.LocationManagerId"/>.
    /// </summary>
    public static async Task<ApplicationResult<LocationManagerProfile>> EnsureCurrentUserIsActiveLocationManagerAsync(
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
            return ApplicationResult<LocationManagerProfile>.Failure(
                new ApplicationError(ApplicationErrorType.Unauthorized, "Current user was not found or is inactive."));
        }

        if (!string.Equals(user.Role, UserRoles.LocationManager, StringComparison.Ordinal))
        {
            return ApplicationResult<LocationManagerProfile>.Failure(
                new ApplicationError(ApplicationErrorType.Forbidden, "Current user is not a location manager."));
        }

        var profile = await context.LocationManagerProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                profile => profile.UserId == user.Id && profile.IsActive,
                cancellationToken);

        if (profile is null)
        {
            return ApplicationResult<LocationManagerProfile>.Failure(
                new ApplicationError(ApplicationErrorType.Forbidden, "Create your location manager profile first."));
        }

        return ApplicationResult<LocationManagerProfile>.Success(profile);
    }
}

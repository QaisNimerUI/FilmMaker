using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.Common;

internal static class CurrentLocationOwnerGuard
{
    /// <summary>
    /// Verifies that the current JWT user is an active <see cref="UserRoles.LocationOwner"/> that
    /// owns an active <see cref="LocationOwnerProfile"/>, and returns that profile as a read-only
    /// (detached) snapshot. Its <see cref="LocationOwnerProfile.Id"/> is the value stored in
    /// <see cref="Location.LocationOwnerId"/>.
    /// </summary>
    public static async Task<ApplicationResult<LocationOwnerProfile>> EnsureCurrentUserIsActiveLocationOwnerAsync(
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
            return ApplicationResult<LocationOwnerProfile>.Failure(
                new ApplicationError(ApplicationErrorType.Unauthorized, "Current user was not found or is inactive."));
        }

        if (!string.Equals(user.Role, UserRoles.LocationOwner, StringComparison.Ordinal))
        {
            return ApplicationResult<LocationOwnerProfile>.Failure(
                new ApplicationError(ApplicationErrorType.Forbidden, "Current user is not a location owner."));
        }

        var profile = await context.LocationOwnerProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                profile => profile.UserId == user.Id && profile.IsActive,
                cancellationToken);

        if (profile is null)
        {
            return ApplicationResult<LocationOwnerProfile>.Failure(
                new ApplicationError(ApplicationErrorType.Forbidden, "Create your location owner profile first."));
        }

        return ApplicationResult<LocationOwnerProfile>.Success(profile);
    }
}

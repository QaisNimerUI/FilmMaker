using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProvider.Common;

internal static class CurrentServiceProviderGuard
{
    /// <summary>
    /// Verifies that the current JWT user is an active <see cref="UserRoles.ServiceProvider"/> that
    /// owns an active <see cref="ServiceProviderProfile"/>, and returns that profile as a read-only
    /// (detached) snapshot. Its <see cref="ServiceProviderProfile.Id"/> is what
    /// <see cref="Service.ServiceProviderId"/> and <see cref="ServiceProviderRequest.ServiceProviderId"/>
    /// store.
    /// </summary>
    public static async Task<ApplicationResult<ServiceProviderProfile>> EnsureCurrentUserIsActiveServiceProviderAsync(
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
            return ApplicationResult<ServiceProviderProfile>.Failure(
                new ApplicationError(ApplicationErrorType.Unauthorized, "Current user was not found or is inactive."));
        }

        if (!string.Equals(user.Role, UserRoles.ServiceProvider, StringComparison.Ordinal))
        {
            return ApplicationResult<ServiceProviderProfile>.Failure(
                new ApplicationError(ApplicationErrorType.Forbidden, "Current user is not a service provider."));
        }

        var profile = await context.ServiceProviderProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                profile => profile.UserId == user.Id && profile.IsActive,
                cancellationToken);

        if (profile is null)
        {
            return ApplicationResult<ServiceProviderProfile>.Failure(
                new ApplicationError(ApplicationErrorType.Forbidden, "Create your service provider profile first."));
        }

        return ApplicationResult<ServiceProviderProfile>.Success(profile);
    }
}

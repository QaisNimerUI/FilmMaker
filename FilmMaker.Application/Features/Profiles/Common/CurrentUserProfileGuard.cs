using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Profiles.Common;

internal static class CurrentUserProfileGuard
{
    public static async Task<ApplicationResult<User>> GetCurrentUserForRoleAsync(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService,
        string expectedRole,
        CancellationToken cancellationToken)
    {
        var user = await context.Users
            .FirstOrDefaultAsync(
                user => user.Id == currentUserService.UserId && user.IsActive,
                cancellationToken);

        if (user is null)
        {
            return ApplicationResult<User>.Failure(
                new ApplicationError(ApplicationErrorType.Unauthorized, "Current user was not found or is inactive."));
        }

        if (!string.Equals(user.Role, expectedRole, StringComparison.Ordinal))
        {
            return ApplicationResult<User>.Failure(
                new ApplicationError(ApplicationErrorType.Forbidden, "Current user role is not allowed to create this profile."));
        }

        return ApplicationResult<User>.Success(user);
    }
}

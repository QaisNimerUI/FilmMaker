using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Admin.VerificationRequests.Common;

internal static class AdminVerificationReviewGuard
{
    /// <summary>
    /// Verifies that the current JWT user is still an active <see cref="UserRoles.Admin"/> that also
    /// owns an active <see cref="AdminProfile"/>, and returns that user as a read-only (detached)
    /// snapshot. Its <see cref="User.Id"/> is the value to store in
    /// <see cref="VerificationRequest.ReviewedByAdminId"/>, because that foreign key targets
    /// <c>AdminProfiles</c> through the <c>AdminProfile.UserId</c> principal key.
    /// </summary>
    public static async Task<ApplicationResult<User>> EnsureCurrentUserIsActiveAdminAsync(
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
            return ApplicationResult<User>.Failure(
                new ApplicationError(ApplicationErrorType.Unauthorized, "Current user was not found or is inactive."));
        }

        if (!string.Equals(user.Role, UserRoles.Admin, StringComparison.Ordinal))
        {
            return ApplicationResult<User>.Failure(
                new ApplicationError(ApplicationErrorType.Forbidden, "Current user role is not allowed to review verification requests."));
        }

        var hasActiveAdminProfile = await context.AdminProfiles
            .AsNoTracking()
            .AnyAsync(
                profile => profile.UserId == user.Id && profile.IsActive,
                cancellationToken);

        if (!hasActiveAdminProfile)
        {
            return ApplicationResult<User>.Failure(
                new ApplicationError(ApplicationErrorType.Forbidden, "Current admin does not have an active admin profile."));
        }

        return ApplicationResult<User>.Success(user);
    }
}

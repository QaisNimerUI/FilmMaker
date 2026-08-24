using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Profiles.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Profiles.Admin.Update;

public sealed record UpdateAdminProfileRequest(string FullName);

public sealed class UpdateAdminProfileUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateAdminProfileUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ProfileUpdatedResponse>> ExecuteAsync(
        UpdateAdminProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userResult = await CurrentUserProfileGuard.GetCurrentUserForRoleAsync(
            _context,
            _currentUserService,
            UserRoles.Admin,
            cancellationToken);

        if (!userResult.IsSuccess)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(userResult.Errors.ToArray());
        }

        var validationError = ProfileValidation.RequiredText(request.FullName, nameof(request.FullName), 200);
        if (validationError is not null)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(validationError);
        }

        var user = userResult.Value!;
        var profile = await _context.AdminProfiles
            .FirstOrDefaultAsync(profile => profile.UserId == user.Id && profile.IsActive, cancellationToken);

        if (profile is null)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Admin profile was not found for the current user."));
        }

        profile.FullName = request.FullName.Trim();
        profile.UpdatedBy = user.Id;
        profile.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ProfileUpdatedResponse>.Success(
            new ProfileUpdatedResponse("Profile updated successfully.", profile.Id, user.Id, user.Role));
    }
}

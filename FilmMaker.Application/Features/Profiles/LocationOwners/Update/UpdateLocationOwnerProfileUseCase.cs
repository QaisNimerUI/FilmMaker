using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Profiles.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Profiles.LocationOwners.Update;

public sealed record UpdateLocationOwnerProfileRequest(
    string FullName,
    string? Iban);

public sealed class UpdateLocationOwnerProfileUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateLocationOwnerProfileUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ProfileUpdatedResponse>> ExecuteAsync(
        UpdateLocationOwnerProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userResult = await CurrentUserProfileGuard.GetCurrentUserForRoleAsync(
            _context,
            _currentUserService,
            UserRoles.LocationOwner,
            cancellationToken);

        if (!userResult.IsSuccess)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(userResult.Errors.ToArray());
        }

        var validationError = ProfileValidation.RequiredText(request.FullName, nameof(request.FullName), 200)
            ?? ProfileValidation.OptionalText(request.Iban, nameof(request.Iban), 100);

        if (validationError is not null)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(validationError);
        }

        var user = userResult.Value!;
        var profile = await _context.LocationOwnerProfiles
            .FirstOrDefaultAsync(profile => profile.UserId == user.Id && profile.IsActive, cancellationToken);

        if (profile is null)
        {
            return ApplicationResult<ProfileUpdatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Location Owner profile was not found for the current user."));
        }

        profile.FullName = request.FullName.Trim();
        profile.Iban = ProfileValidation.NormalizeOptionalText(request.Iban);
        profile.UpdatedBy = user.Id;
        profile.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ProfileUpdatedResponse>.Success(
            new ProfileUpdatedResponse("Profile updated successfully.", profile.Id, user.Id, user.Role));
    }
}

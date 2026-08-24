using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Profiles.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Profiles.Admin.Create;

public sealed record CreateAdminProfileRequest(string FullName);

public sealed class CreateAdminProfileUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateAdminProfileUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ProfileCreatedResponse>> ExecuteAsync(
        CreateAdminProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userResult = await CurrentUserProfileGuard.GetCurrentUserForRoleAsync(
            _context,
            _currentUserService,
            UserRoles.Admin,
            cancellationToken);

        if (!userResult.IsSuccess)
        {
            return ApplicationResult<ProfileCreatedResponse>.Failure(userResult.Errors.ToArray());
        }

        var validationError = ProfileValidation.RequiredText(request.FullName, nameof(request.FullName), 200);
        if (validationError is not null)
        {
            return ApplicationResult<ProfileCreatedResponse>.Failure(validationError);
        }

        var user = userResult.Value!;
        if (await _context.AdminProfiles.AnyAsync(profile => profile.UserId == user.Id, cancellationToken))
        {
            return ApplicationResult<ProfileCreatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Admin profile already exists for the current user."));
        }

        var profile = new AdminProfile
        {
            UserId = user.Id,
            FullName = request.FullName.Trim(),
            IsActive = true,
            CreatedBy = user.Id
        };

        _context.AdminProfiles.Add(profile);
        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ProfileCreatedResponse>.Success(
            new ProfileCreatedResponse("Profile created successfully.", profile.Id, user.Id, user.Role));
    }
}

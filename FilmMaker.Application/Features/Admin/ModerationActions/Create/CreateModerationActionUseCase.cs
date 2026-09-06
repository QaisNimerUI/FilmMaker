using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Admin.Common;
using FilmMaker.Application.Features.Admin.ModerationActions.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Admin.ModerationActions.Create;

public sealed record CreateModerationActionRequest(
    string TargetEntityType,
    long TargetEntityId,
    string ActionType,
    string? Reason);

/// <summary>
/// An admin disables / enables / hides / (soft) deletes / restores a target entity, and the action
/// is recorded in <c>ModerationActions</c>. The target mutation and the log row are written in the
/// same transaction. Ownership rules are never bypassed - only the target's own
/// <c>IsActive</c> (or, for <see cref="ModerationActionTypes.Hide"/> on a location,
/// <c>IsThisLocationPublic</c>) is touched.
/// </summary>
public sealed class CreateModerationActionUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateModerationActionUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ModerationActionResponse>> ExecuteAsync(
        CreateModerationActionRequest request,
        CancellationToken cancellationToken)
    {
        var adminResult = await CurrentAdminGuard.EnsureCurrentUserIsActiveAdminAsync(
            _context, _currentUserService, cancellationToken);

        if (!adminResult.IsSuccess)
        {
            return ApplicationResult<ModerationActionResponse>.Failure(adminResult.Errors.ToArray());
        }

        if (!ModerationTargetTypes.IsKnown(request.TargetEntityType))
        {
            return ApplicationResult<ModerationActionResponse>.Failure(new ApplicationError(
                ApplicationErrorType.Validation,
                $"Target entity type must be one of: {string.Join(", ", ModerationTargetTypes.All)}.",
                "targetEntityType"));
        }

        if (!ModerationActionTypes.IsKnown(request.ActionType))
        {
            return ApplicationResult<ModerationActionResponse>.Failure(new ApplicationError(
                ApplicationErrorType.Validation,
                $"Action type must be one of: {string.Join(", ", ModerationActionTypes.All)}.",
                "actionType"));
        }

        var applyResult = await ApplyAsync(
            request.TargetEntityType,
            request.TargetEntityId,
            request.ActionType,
            _currentUserService.UserId,
            cancellationToken);

        if (!applyResult.IsSuccess)
        {
            return ApplicationResult<ModerationActionResponse>.Failure(applyResult.Errors.ToArray());
        }

        var moderationAction = new ModerationAction
        {
            AdminId = adminResult.Value!.Id,
            TargetEntityType = request.TargetEntityType,
            TargetEntityId = request.TargetEntityId,
            ActionType = request.ActionType,
            Reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim(),
            IsActive = true,
            CreatedBy = _currentUserService.UserId
        };

        _context.ModerationActions.Add(moderationAction);
        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.ModerationActions
            .AsNoTracking()
            .Where(saved => saved.Id == moderationAction.Id)
            .Select(ModerationActionProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ModerationActionResponse>.Success(response);
    }

    private async Task<ApplicationResult<bool>> ApplyAsync(
        string targetType,
        long targetId,
        string actionType,
        long currentUserId,
        CancellationToken cancellationToken)
    {
        var activate = actionType is ModerationActionTypes.Enable or ModerationActionTypes.Restore;
        var hide = actionType == ModerationActionTypes.Hide;
        var now = DateTime.UtcNow;

        switch (targetType)
        {
            case ModerationTargetTypes.User:
            {
                if (hide)
                {
                    return NotSupported("Hide is not supported for a user.");
                }

                var user = await _context.Users.FirstOrDefaultAsync(user => user.Id == targetId, cancellationToken);
                if (user is null)
                {
                    return NotFound("User");
                }

                if (string.Equals(user.Role, UserRoles.Admin, StringComparison.Ordinal))
                {
                    return Forbidden("An admin account cannot be moderated.");
                }

                if (user.Id == currentUserId)
                {
                    return Forbidden("You cannot moderate your own account.");
                }

                return SetActive(user.IsActive, activate, () =>
                {
                    user.IsActive = activate;
                    user.UpdatedAt = now;
                    user.UpdatedBy = currentUserId;
                });
            }

            case ModerationTargetTypes.Location:
            {
                var location = await _context.Locations.FirstOrDefaultAsync(location => location.Id == targetId, cancellationToken);
                if (location is null)
                {
                    return NotFound("Location");
                }

                if (hide)
                {
                    if (!location.IsThisLocationPublic)
                    {
                        return Conflict("This location is already hidden from public listings.");
                    }

                    location.IsThisLocationPublic = false;
                    location.UpdatedAt = now;
                    location.UpdatedBy = currentUserId;
                    return ApplicationResult<bool>.Success(true);
                }

                return SetActive(location.IsActive, activate, () =>
                {
                    location.IsActive = activate;
                    location.UpdatedAt = now;
                    location.UpdatedBy = currentUserId;
                });
            }

            case ModerationTargetTypes.Service:
            {
                if (hide)
                {
                    return NotSupported("Hide is not supported for a service.");
                }

                var service = await _context.Services.FirstOrDefaultAsync(service => service.Id == targetId, cancellationToken);
                if (service is null)
                {
                    return NotFound("Service");
                }

                return SetActive(service.IsActive, activate, () =>
                {
                    service.IsActive = activate;
                    service.UpdatedAt = now;
                    service.UpdatedBy = currentUserId;
                });
            }

            case ModerationTargetTypes.LocationMedia:
            {
                if (hide)
                {
                    return NotSupported("Hide is not supported for location media.");
                }

                var medium = await _context.LocationMedia.FirstOrDefaultAsync(medium => medium.Id == targetId, cancellationToken);
                if (medium is null)
                {
                    return NotFound("Location media");
                }

                return SetActive(medium.IsActive, activate, () =>
                {
                    medium.IsActive = activate;
                    medium.UpdatedAt = now;
                    medium.UpdatedBy = currentUserId;
                });
            }

            case ModerationTargetTypes.ServiceImage:
            {
                if (hide)
                {
                    return NotSupported("Hide is not supported for a service image.");
                }

                var image = await _context.ServiceImages.FirstOrDefaultAsync(image => image.Id == targetId, cancellationToken);
                if (image is null)
                {
                    return NotFound("Service image");
                }

                return SetActive(image.IsActive, activate, () =>
                {
                    image.IsActive = activate;
                    image.UpdatedAt = now;
                    image.UpdatedBy = currentUserId;
                });
            }

            default:
                return NotSupported("Unsupported target entity type.");
        }

        static ApplicationResult<bool> SetActive(bool currentlyActive, bool targetActive, Action apply)
        {
            if (currentlyActive == targetActive)
            {
                return Conflict(targetActive
                    ? "The target is already active."
                    : "The target is already inactive.");
            }

            apply();
            return ApplicationResult<bool>.Success(true);
        }

        static ApplicationResult<bool> NotFound(string label) =>
            ApplicationResult<bool>.Failure(new ApplicationError(ApplicationErrorType.NotFound, $"{label} was not found.", "targetEntityId"));

        static ApplicationResult<bool> NotSupported(string message) =>
            ApplicationResult<bool>.Failure(new ApplicationError(ApplicationErrorType.Validation, message, "actionType"));

        static ApplicationResult<bool> Forbidden(string message) =>
            ApplicationResult<bool>.Failure(new ApplicationError(ApplicationErrorType.Forbidden, message));

        static ApplicationResult<bool> Conflict(string message) =>
            ApplicationResult<bool>.Failure(new ApplicationError(ApplicationErrorType.Conflict, message));
    }
}

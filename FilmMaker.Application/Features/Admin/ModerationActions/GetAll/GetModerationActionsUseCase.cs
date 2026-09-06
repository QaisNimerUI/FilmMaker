using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Admin.Common;
using FilmMaker.Application.Features.Admin.ModerationActions.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Admin.ModerationActions.GetAll;

/// <summary>The moderation-action log, newest first, with optional filters.</summary>
public sealed class GetModerationActionsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetModerationActionsUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<ModerationActionSummaryResponse>>> ExecuteAsync(
        string? targetEntityType,
        long? targetEntityId,
        string? actionType,
        CancellationToken cancellationToken)
    {
        var adminResult = await CurrentAdminGuard.EnsureCurrentUserIsActiveAdminAsync(
            _context, _currentUserService, cancellationToken);

        if (!adminResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<ModerationActionSummaryResponse>>.Failure(adminResult.Errors.ToArray());
        }

        if (targetEntityType is not null && !ModerationTargetTypes.IsKnown(targetEntityType))
        {
            return ApplicationResult<IReadOnlyList<ModerationActionSummaryResponse>>.Failure(new ApplicationError(
                ApplicationErrorType.Validation,
                $"Target entity type must be one of: {string.Join(", ", ModerationTargetTypes.All)}.",
                "targetEntityType"));
        }

        if (actionType is not null && !ModerationActionTypes.IsKnown(actionType))
        {
            return ApplicationResult<IReadOnlyList<ModerationActionSummaryResponse>>.Failure(new ApplicationError(
                ApplicationErrorType.Validation,
                $"Action type must be one of: {string.Join(", ", ModerationActionTypes.All)}.",
                "actionType"));
        }

        var query = _context.ModerationActions
            .AsNoTracking()
            .Where(action => action.IsActive);

        if (targetEntityType is not null)
        {
            query = query.Where(action => action.TargetEntityType == targetEntityType);
        }

        if (targetEntityId is not null)
        {
            query = query.Where(action => action.TargetEntityId == targetEntityId);
        }

        if (actionType is not null)
        {
            query = query.Where(action => action.ActionType == actionType);
        }

        var actions = await query
            .OrderByDescending(action => action.CreatedAt)
            .Select(ModerationActionProjections.ToSummary)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<ModerationActionSummaryResponse>>.Success(actions);
    }
}

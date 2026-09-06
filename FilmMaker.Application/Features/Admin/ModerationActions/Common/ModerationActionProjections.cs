using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.Admin.ModerationActions.Common;

internal static class ModerationActionProjections
{
    public static readonly Expression<Func<ModerationAction, ModerationActionSummaryResponse>> ToSummary =
        action => new ModerationActionSummaryResponse(
            action.Id,
            action.AdminId,
            action.TargetEntityType,
            action.TargetEntityId,
            action.ActionType,
            action.Reason,
            action.CreatedAt);

    public static readonly Expression<Func<ModerationAction, ModerationActionResponse>> ToDetail =
        action => new ModerationActionResponse(
            action.Id,
            action.AdminId,
            action.Admin.FullName,
            action.TargetEntityType,
            action.TargetEntityId,
            action.ActionType,
            action.Reason,
            action.CreatedAt,
            action.UpdatedAt);
}

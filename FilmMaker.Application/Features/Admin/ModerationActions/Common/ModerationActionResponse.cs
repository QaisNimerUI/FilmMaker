namespace FilmMaker.Application.Features.Admin.ModerationActions.Common;

public sealed record ModerationActionSummaryResponse(
    long Id,
    long AdminId,
    string TargetEntityType,
    long TargetEntityId,
    string ActionType,
    string? Reason,
    DateTime CreatedAt);

public sealed record ModerationActionResponse(
    long Id,
    long AdminId,
    string AdminName,
    string TargetEntityType,
    long TargetEntityId,
    string ActionType,
    string? Reason,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

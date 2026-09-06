namespace FilmMaker.Application.Features.Notifications.Common;

public sealed record NotificationResponse(
    long Id,
    string NotificationType,
    string Title,
    string Message,
    string? RelatedEntityType,
    long? RelatedEntityId,
    bool IsRead,
    DateTime CreatedAt);

using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.Notifications.Common;

/// <summary>
/// Queues a <see cref="Notification"/> onto the change tracker; the calling use case owns the
/// <c>SaveChangesAsync</c> so the notification is written in the same transaction as the event that
/// raised it.
/// </summary>
internal static class NotificationWriter
{
    public static void Add(
        IFilmMakerDbContext context,
        long recipientUserId,
        string notificationType,
        string title,
        string message,
        string relatedEntityType,
        long relatedEntityId,
        long createdByUserId)
    {
        context.Notifications.Add(new Notification
        {
            UserId = recipientUserId,
            NotificationType = notificationType,
            Title = title,
            Message = message,
            RelatedEntityType = relatedEntityType,
            RelatedEntityId = relatedEntityId,
            IsRead = false,
            IsActive = true,
            CreatedBy = createdByUserId
        });
    }
}

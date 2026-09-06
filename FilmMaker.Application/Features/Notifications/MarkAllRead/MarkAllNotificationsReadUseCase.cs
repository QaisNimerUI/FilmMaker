using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Notifications.MarkAllRead;

public sealed record MarkAllNotificationsReadResponse(string Message, int MarkedCount);

public sealed class MarkAllNotificationsReadUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public MarkAllNotificationsReadUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<MarkAllNotificationsReadResponse> ExecuteAsync(CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        var unread = await _context.Notifications
            .Where(notification => notification.UserId == userId && notification.IsActive && !notification.IsRead)
            .ToListAsync(cancellationToken);

        if (unread.Count == 0)
        {
            return new MarkAllNotificationsReadResponse("No unread notifications.", 0);
        }

        var now = DateTime.UtcNow;

        foreach (var notification in unread)
        {
            notification.IsRead = true;
            notification.UpdatedAt = now;
            notification.UpdatedBy = userId;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return new MarkAllNotificationsReadResponse($"{unread.Count} notification(s) marked as read.", unread.Count);
    }
}

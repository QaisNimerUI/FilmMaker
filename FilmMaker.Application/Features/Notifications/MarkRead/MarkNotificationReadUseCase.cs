using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Notifications.MarkRead;

public sealed record NotificationReadResponse(string Message, long Id, bool IsRead);

public sealed class MarkNotificationReadUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public MarkNotificationReadUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<NotificationReadResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        var notification = await _context.Notifications
            .FirstOrDefaultAsync(
                notification => notification.Id == id && notification.UserId == userId && notification.IsActive,
                cancellationToken);

        if (notification is null)
        {
            return ApplicationResult<NotificationReadResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Notification was not found."));
        }

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            notification.UpdatedAt = DateTime.UtcNow;
            notification.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);
        }

        return ApplicationResult<NotificationReadResponse>.Success(
            new NotificationReadResponse("Notification marked as read.", notification.Id, notification.IsRead));
    }
}

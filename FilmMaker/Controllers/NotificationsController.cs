using FilmMaker.Application.Features.Notifications.Common;
using FilmMaker.Application.Features.Notifications.GetMine;
using FilmMaker.Application.Features.Notifications.MarkAllRead;
using FilmMaker.Application.Features.Notifications.MarkRead;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers;

[ApiController]
[Authorize]
[Route("api/notifications")]
public sealed class NotificationsController : ControllerBase
{
    private readonly GetMyNotificationsUseCase _getMyNotifications;
    private readonly MarkNotificationReadUseCase _markNotificationRead;
    private readonly MarkAllNotificationsReadUseCase _markAllNotificationsRead;

    public NotificationsController(
        GetMyNotificationsUseCase getMyNotifications,
        MarkNotificationReadUseCase markNotificationRead,
        MarkAllNotificationsReadUseCase markAllNotificationsRead)
    {
        _getMyNotifications = getMyNotifications;
        _markNotificationRead = markNotificationRead;
        _markAllNotificationsRead = markAllNotificationsRead;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NotificationResponse>>> GetMyNotifications(
        [FromQuery] bool unreadOnly = false,
        CancellationToken cancellationToken = default)
    {
        var notifications = await _getMyNotifications.ExecuteAsync(unreadOnly, cancellationToken);

        return Ok(notifications);
    }

    [HttpPost("{id:long}/mark-read")]
    public async Task<ActionResult<NotificationReadResponse>> MarkRead(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _markNotificationRead.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("mark-all-read")]
    public async Task<ActionResult<MarkAllNotificationsReadResponse>> MarkAllRead(
        CancellationToken cancellationToken)
    {
        var response = await _markAllNotificationsRead.ExecuteAsync(cancellationToken);

        return Ok(response);
    }
}

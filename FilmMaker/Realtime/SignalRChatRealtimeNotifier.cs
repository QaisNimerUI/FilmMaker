using FilmMaker.Application.Abstractions.Realtime;
using FilmMaker.Application.Features.Conversations.Common;
using Microsoft.AspNetCore.SignalR;

namespace FilmMaker.API.Realtime;

/// <summary>SignalR implementation of <see cref="IChatRealtimeNotifier"/>. Targets clients by user id.</summary>
public sealed class SignalRChatRealtimeNotifier : IChatRealtimeNotifier
{
    private readonly IHubContext<ChatHub> _hubContext;

    public SignalRChatRealtimeNotifier(IHubContext<ChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task MessageSentAsync(
        IReadOnlyCollection<long> recipientUserIds,
        MessageResponse message,
        CancellationToken cancellationToken)
    {
        return _hubContext.Clients
            .Users(ToUserIds(recipientUserIds))
            .SendAsync("ReceiveMessage", message, cancellationToken);
    }

    public Task MessagesReadAsync(
        IReadOnlyCollection<long> recipientUserIds,
        long conversationId,
        IReadOnlyCollection<long> messageIds,
        long readByUserId,
        CancellationToken cancellationToken)
    {
        return _hubContext.Clients
            .Users(ToUserIds(recipientUserIds))
            .SendAsync("MessagesRead", new { conversationId, messageIds, readByUserId }, cancellationToken);
    }

    private static IReadOnlyList<string> ToUserIds(IReadOnlyCollection<long> userIds)
    {
        return userIds.Select(id => id.ToString()).ToList();
    }
}

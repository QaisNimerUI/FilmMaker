using FilmMaker.Application.Features.Conversations.Common;

namespace FilmMaker.Application.Abstractions.Realtime;

/// <summary>
/// Pushes chat events to connected clients in real time. The REST endpoints stay the source of
/// truth (a message is persisted before it is pushed); this is a best-effort delivery layer on
/// top. The implementation lives in the API layer (SignalR) so the Application layer keeps no
/// transport dependency.
/// </summary>
public interface IChatRealtimeNotifier
{
    /// <summary>A new message was sent; deliver it to the given recipients.</summary>
    Task MessageSentAsync(
        IReadOnlyCollection<long> recipientUserIds,
        MessageResponse message,
        CancellationToken cancellationToken);

    /// <summary>Messages in a conversation were marked read by one user; tell the other participants.</summary>
    Task MessagesReadAsync(
        IReadOnlyCollection<long> recipientUserIds,
        long conversationId,
        IReadOnlyCollection<long> messageIds,
        long readByUserId,
        CancellationToken cancellationToken);
}

using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Abstractions.Realtime;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Conversations.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Conversations.Messages.MarkAllRead;

/// <summary>Marks every unread incoming message in the conversation as read.</summary>
public sealed class MarkAllMessagesReadUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IChatRealtimeNotifier _realtimeNotifier;

    public MarkAllMessagesReadUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService,
        IChatRealtimeNotifier realtimeNotifier)
    {
        _context = context;
        _currentUserService = currentUserService;
        _realtimeNotifier = realtimeNotifier;
    }

    public async Task<ApplicationResult<ConversationStateResponse>> ExecuteAsync(
        long conversationId,
        CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;

        var participantResult = await ActiveParticipant.EnsureAsync(_context, conversationId, currentUserId, cancellationToken);
        if (!participantResult.IsSuccess)
        {
            return ApplicationResult<ConversationStateResponse>.Failure(participantResult.Errors.ToArray());
        }

        var unread = await _context.Messages
            .Where(message => message.ConversationId == conversationId
                && message.IsActive
                && message.SenderUserId != currentUserId
                && !message.IsRead)
            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;

        foreach (var message in unread)
        {
            message.IsRead = true;
            message.UpdatedAt = now;
            message.UpdatedBy = currentUserId;
        }

        if (unread.Count > 0)
        {
            await _context.SaveChangesAsync(cancellationToken);

            var recipientUserIds = await _context.ConversationParticipants
                .Where(participant => participant.ConversationId == conversationId
                    && participant.IsActive
                    && participant.UserId != currentUserId)
                .Select(participant => participant.UserId)
                .ToListAsync(cancellationToken);

            if (recipientUserIds.Count > 0)
            {
                try
                {
                    await _realtimeNotifier.MessagesReadAsync(
                        recipientUserIds,
                        conversationId,
                        unread.Select(message => message.Id).ToList(),
                        currentUserId,
                        cancellationToken);
                }
                catch
                {
                    // Real-time delivery is best-effort.
                }
            }
        }

        return ApplicationResult<ConversationStateResponse>.Success(
            new ConversationStateResponse($"{unread.Count} message(s) marked as read.", conversationId));
    }
}

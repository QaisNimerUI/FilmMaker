using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Abstractions.Realtime;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Conversations.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Conversations.Messages.MarkRead;

/// <summary>A participant marks one incoming message as read. Idempotent; the sender cannot mark their own.</summary>
public sealed class MarkMessageReadUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IChatRealtimeNotifier _realtimeNotifier;

    public MarkMessageReadUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService,
        IChatRealtimeNotifier realtimeNotifier)
    {
        _context = context;
        _currentUserService = currentUserService;
        _realtimeNotifier = realtimeNotifier;
    }

    public async Task<ApplicationResult<MessageResponse>> ExecuteAsync(
        long conversationId,
        long messageId,
        CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;

        var participantResult = await ActiveParticipant.EnsureAsync(_context, conversationId, currentUserId, cancellationToken);
        if (!participantResult.IsSuccess)
        {
            return ApplicationResult<MessageResponse>.Failure(participantResult.Errors.ToArray());
        }

        var message = await _context.Messages
            .FirstOrDefaultAsync(
                message => message.Id == messageId && message.ConversationId == conversationId && message.IsActive,
                cancellationToken);

        if (message is null)
        {
            return ApplicationResult<MessageResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Message was not found."));
        }

        if (message.SenderUserId == currentUserId)
        {
            return ApplicationResult<MessageResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "You cannot mark your own message as read."));
        }

        if (!message.IsRead)
        {
            message.IsRead = true;
            message.UpdatedAt = DateTime.UtcNow;
            message.UpdatedBy = currentUserId;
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
                        recipientUserIds, conversationId, new[] { message.Id }, currentUserId, cancellationToken);
                }
                catch
                {
                    // Real-time delivery is best-effort.
                }
            }
        }

        var response = await _context.Messages
            .AsNoTracking()
            .Where(saved => saved.Id == message.Id)
            .Select(ConversationProjections.MessageToResponse)
            .FirstAsync(cancellationToken);

        return ApplicationResult<MessageResponse>.Success(response);
    }
}

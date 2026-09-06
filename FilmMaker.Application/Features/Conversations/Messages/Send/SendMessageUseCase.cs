using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Abstractions.Realtime;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Conversations.Common;
using FilmMaker.Application.Features.Notifications.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Conversations.Messages.Send;

public sealed record SendMessageRequest(string Content);

/// <summary>
/// An active participant sends a message. It is persisted first, then every other active
/// participant gets a notification and a real-time push.
/// </summary>
public sealed class SendMessageUseCase
{
    public const int MaxContentLength = 4000;

    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IChatRealtimeNotifier _realtimeNotifier;

    public SendMessageUseCase(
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
        SendMessageRequest request,
        CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;

        var participantResult = await ActiveParticipant.EnsureAsync(_context, conversationId, currentUserId, cancellationToken);
        if (!participantResult.IsSuccess)
        {
            return ApplicationResult<MessageResponse>.Failure(participantResult.Errors.ToArray());
        }

        if (!participantResult.Value)
        {
            return ApplicationResult<MessageResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This conversation is no longer active."));
        }

        var content = request.Content?.Trim();

        if (string.IsNullOrEmpty(content))
        {
            return ApplicationResult<MessageResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Message content is required.", "content"));
        }

        if (content.Length > MaxContentLength)
        {
            return ApplicationResult<MessageResponse>.Failure(new ApplicationError(
                ApplicationErrorType.Validation, $"Message content cannot exceed {MaxContentLength} characters.", "content"));
        }

        var now = DateTime.UtcNow;

        var message = new Message
        {
            ConversationId = conversationId,
            SenderUserId = currentUserId,
            MessageContent = content,
            SentAt = now,
            IsRead = false,
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.Messages.Add(message);

        var conversation = await _context.Conversations
            .FirstAsync(conversation => conversation.Id == conversationId, cancellationToken);
        conversation.UpdatedAt = now;
        conversation.UpdatedBy = currentUserId;

        await _context.SaveChangesAsync(cancellationToken);

        var recipientUserIds = await _context.ConversationParticipants
            .Where(participant => participant.ConversationId == conversationId
                && participant.IsActive
                && participant.UserId != currentUserId)
            .Select(participant => participant.UserId)
            .ToListAsync(cancellationToken);

        foreach (var recipientUserId in recipientUserIds)
        {
            NotificationWriter.Add(
                _context,
                recipientUserId,
                NotificationTypes.NewMessage,
                "New message",
                "You have a new message.",
                NotificationRelatedEntityTypes.Conversation,
                conversationId,
                currentUserId);
        }

        if (recipientUserIds.Count > 0)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        var response = await _context.Messages
            .AsNoTracking()
            .Where(saved => saved.Id == message.Id)
            .Select(ConversationProjections.MessageToResponse)
            .FirstAsync(cancellationToken);

        if (recipientUserIds.Count > 0)
        {
            try
            {
                await _realtimeNotifier.MessageSentAsync(recipientUserIds, response, cancellationToken);
            }
            catch
            {
                // Real-time delivery is best-effort; the message is already persisted.
            }
        }

        return ApplicationResult<MessageResponse>.Success(response);
    }
}

using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.Conversations.Common;

internal static class ConversationProjections
{
    public static readonly Expression<Func<Conversation, ConversationDetailResponse>> ToDetail =
        conversation => new ConversationDetailResponse(
            conversation.Id,
            conversation.ConversationParticipants
                .Where(participant => participant.IsActive)
                .OrderBy(participant => participant.JoinedAt)
                .Select(participant => new ConversationParticipantResponse(
                    participant.UserId,
                    participant.User.Email,
                    participant.User.Role,
                    participant.JoinedAt))
                .ToList(),
            conversation.IsActive,
            conversation.CreatedAt,
            conversation.UpdatedAt);

    public static readonly Expression<Func<Message, MessageResponse>> MessageToResponse =
        message => new MessageResponse(
            message.Id,
            message.ConversationId,
            message.SenderUserId,
            message.SenderUser.Email,
            message.MessageContent,
            message.SentAt,
            message.IsRead);
}

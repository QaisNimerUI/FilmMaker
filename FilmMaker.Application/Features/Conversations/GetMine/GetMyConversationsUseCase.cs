using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Conversations.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Conversations.GetMine;

/// <summary>Every conversation the current user is an active participant of, most-recently-active first.</summary>
public sealed class GetMyConversationsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyConversationsUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<ConversationSummaryResponse>>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;

        var conversations = await _context.Conversations
            .AsNoTracking()
            .Where(conversation => conversation.ConversationParticipants
                .Any(participant => participant.UserId == currentUserId && participant.IsActive))
            .Select(conversation => new
            {
                conversation.Id,
                conversation.IsActive,
                conversation.CreatedAt,
                Participants = conversation.ConversationParticipants
                    .Where(participant => participant.IsActive)
                    .OrderBy(participant => participant.JoinedAt)
                    .Select(participant => new ConversationParticipantResponse(
                        participant.UserId,
                        participant.User.Email,
                        participant.User.Role,
                        participant.JoinedAt))
                    .ToList(),
                LastMessage = conversation.Messages
                    .Where(message => message.IsActive)
                    .OrderByDescending(message => message.SentAt)
                    .Select(message => new { message.MessageContent, message.SentAt })
                    .FirstOrDefault(),
                UnreadCount = conversation.Messages
                    .Count(message => message.IsActive && message.SenderUserId != currentUserId && !message.IsRead)
            })
            .ToListAsync(cancellationToken);

        var result = conversations
            .OrderByDescending(conversation => conversation.LastMessage != null ? conversation.LastMessage.SentAt : conversation.CreatedAt)
            .Select(conversation => new ConversationSummaryResponse(
                conversation.Id,
                conversation.Participants,
                conversation.LastMessage?.MessageContent is { } content
                    ? (content.Length > 120 ? content[..120] : content)
                    : null,
                conversation.LastMessage?.SentAt,
                conversation.UnreadCount,
                conversation.IsActive,
                conversation.CreatedAt))
            .ToList();

        return ApplicationResult<IReadOnlyList<ConversationSummaryResponse>>.Success(result);
    }
}

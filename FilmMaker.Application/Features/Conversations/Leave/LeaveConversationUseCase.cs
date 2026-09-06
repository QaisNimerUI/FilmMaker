using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Conversations.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Conversations.Leave;

/// <summary>
/// The current user leaves a conversation. If fewer than two active participants remain, the
/// conversation itself is closed (<c>IsActive = false</c>).
/// </summary>
public sealed class LeaveConversationUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public LeaveConversationUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ConversationStateResponse>> ExecuteAsync(
        long conversationId,
        CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;

        var participant = await _context.ConversationParticipants
            .FirstOrDefaultAsync(
                participant => participant.ConversationId == conversationId
                    && participant.UserId == currentUserId
                    && participant.IsActive,
                cancellationToken);

        if (participant is null)
        {
            return ApplicationResult<ConversationStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Conversation was not found."));
        }

        var now = DateTime.UtcNow;

        participant.IsActive = false;
        participant.LeftAt = now;
        participant.UpdatedAt = now;
        participant.UpdatedBy = currentUserId;

        var remainingActive = await _context.ConversationParticipants
            .CountAsync(
                other => other.ConversationId == conversationId
                    && other.IsActive
                    && other.Id != participant.Id,
                cancellationToken);

        if (remainingActive < 2)
        {
            var conversation = await _context.Conversations
                .FirstAsync(conversation => conversation.Id == conversationId, cancellationToken);

            conversation.IsActive = false;
            conversation.UpdatedAt = now;
            conversation.UpdatedBy = currentUserId;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ConversationStateResponse>.Success(
            new ConversationStateResponse("You have left the conversation.", conversationId));
    }
}

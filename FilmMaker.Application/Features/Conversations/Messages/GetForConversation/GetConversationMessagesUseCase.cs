using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Conversations.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Conversations.Messages.GetForConversation;

/// <summary>Every message in a conversation the current user takes part in, oldest first.</summary>
public sealed class GetConversationMessagesUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetConversationMessagesUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<MessageResponse>>> ExecuteAsync(
        long conversationId,
        CancellationToken cancellationToken)
    {
        var participantResult = await ActiveParticipant.EnsureAsync(_context, conversationId, _currentUserService.UserId, cancellationToken);

        if (!participantResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<MessageResponse>>.Failure(participantResult.Errors.ToArray());
        }

        var messages = await _context.Messages
            .AsNoTracking()
            .Where(message => message.ConversationId == conversationId && message.IsActive)
            .OrderBy(message => message.SentAt)
            .Select(ConversationProjections.MessageToResponse)
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<MessageResponse>>.Success(messages);
    }
}

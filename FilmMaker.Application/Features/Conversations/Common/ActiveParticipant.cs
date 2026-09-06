using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Conversations.Common;

internal static class ActiveParticipant
{
    /// <summary>
    /// Confirms the current user is an active participant of the conversation. A missing
    /// conversation and one the user is not part of both return the same <c>NotFound</c>, so
    /// membership is never disclosed. Returns the conversation's <c>IsActive</c> flag so callers
    /// can decide whether a closed conversation is acceptable for their operation.
    /// </summary>
    public static async Task<ApplicationResult<bool>> EnsureAsync(
        IFilmMakerDbContext context,
        long conversationId,
        long userId,
        CancellationToken cancellationToken)
    {
        var conversationIsActive = await context.ConversationParticipants
            .AsNoTracking()
            .Where(participant => participant.ConversationId == conversationId
                && participant.UserId == userId
                && participant.IsActive)
            .Select(participant => (bool?)participant.Conversation.IsActive)
            .FirstOrDefaultAsync(cancellationToken);

        return conversationIsActive is null
            ? ApplicationResult<bool>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Conversation was not found."))
            : ApplicationResult<bool>.Success(conversationIsActive.Value);
    }
}

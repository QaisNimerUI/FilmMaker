using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Conversations.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Conversations.Create;

public sealed record CreateConversationRequest(IReadOnlyList<long> ParticipantUserIds);

/// <summary>
/// Starts a conversation between the current user and the listed participants (at least one other,
/// all active users). When the result would be a two-person conversation that already exists, that
/// existing conversation is returned instead of creating a duplicate.
/// </summary>
public sealed class CreateConversationUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateConversationUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ConversationDetailResponse>> ExecuteAsync(
        CreateConversationRequest request,
        CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;

        var otherUserIds = (request.ParticipantUserIds ?? Array.Empty<long>())
            .Where(id => id != currentUserId)
            .Distinct()
            .ToList();

        if (otherUserIds.Count == 0)
        {
            return ApplicationResult<ConversationDetailResponse>.Failure(new ApplicationError(
                ApplicationErrorType.Validation, "Add at least one other participant.", "participantUserIds"));
        }

        var activeCount = await _context.Users
            .CountAsync(user => otherUserIds.Contains(user.Id) && user.IsActive, cancellationToken);

        if (activeCount != otherUserIds.Count)
        {
            return ApplicationResult<ConversationDetailResponse>.Failure(new ApplicationError(
                ApplicationErrorType.Validation, "One or more participants were not found or are inactive.", "participantUserIds"));
        }

        if (otherUserIds.Count == 1)
        {
            var otherUserId = otherUserIds[0];

            var existingId = await _context.Conversations
                .Where(conversation => conversation.IsActive
                    && conversation.ConversationParticipants.Count(participant => participant.IsActive) == 2
                    && conversation.ConversationParticipants.Any(participant => participant.IsActive && participant.UserId == currentUserId)
                    && conversation.ConversationParticipants.Any(participant => participant.IsActive && participant.UserId == otherUserId))
                .Select(conversation => (long?)conversation.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (existingId is not null)
            {
                return await LoadDetailAsync(existingId.Value, cancellationToken);
            }
        }

        var now = DateTime.UtcNow;

        var conversation = new Conversation
        {
            IsActive = true,
            CreatedBy = currentUserId,
            ConversationParticipants = new List<ConversationParticipant>
            {
                new() { UserId = currentUserId, JoinedAt = now, IsActive = true, CreatedBy = currentUserId }
            }
        };

        foreach (var otherUserId in otherUserIds)
        {
            conversation.ConversationParticipants.Add(new ConversationParticipant
            {
                UserId = otherUserId,
                JoinedAt = now,
                IsActive = true,
                CreatedBy = currentUserId
            });
        }

        _context.Conversations.Add(conversation);
        await _context.SaveChangesAsync(cancellationToken);

        return await LoadDetailAsync(conversation.Id, cancellationToken);
    }

    private async Task<ApplicationResult<ConversationDetailResponse>> LoadDetailAsync(
        long conversationId,
        CancellationToken cancellationToken)
    {
        var detail = await _context.Conversations
            .AsNoTracking()
            .Where(conversation => conversation.Id == conversationId)
            .Select(ConversationProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ConversationDetailResponse>.Success(detail);
    }
}

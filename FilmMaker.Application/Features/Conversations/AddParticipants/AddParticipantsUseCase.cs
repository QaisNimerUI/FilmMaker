using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Conversations.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Conversations.AddParticipants;

public sealed record AddParticipantsRequest(IReadOnlyList<long> UserIds);

/// <summary>An active participant adds one or more active users to the conversation.</summary>
public sealed class AddParticipantsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public AddParticipantsUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ConversationDetailResponse>> ExecuteAsync(
        long conversationId,
        AddParticipantsRequest request,
        CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;

        var participantResult = await ActiveParticipant.EnsureAsync(_context, conversationId, currentUserId, cancellationToken);
        if (!participantResult.IsSuccess)
        {
            return ApplicationResult<ConversationDetailResponse>.Failure(participantResult.Errors.ToArray());
        }

        if (!participantResult.Value)
        {
            return ApplicationResult<ConversationDetailResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This conversation is no longer active."));
        }

        var userIds = (request.UserIds ?? Array.Empty<long>())
            .Where(id => id != currentUserId)
            .Distinct()
            .ToList();

        if (userIds.Count == 0)
        {
            return ApplicationResult<ConversationDetailResponse>.Failure(new ApplicationError(
                ApplicationErrorType.Validation, "Provide at least one user to add.", "userIds"));
        }

        var activeCount = await _context.Users
            .CountAsync(user => userIds.Contains(user.Id) && user.IsActive, cancellationToken);

        if (activeCount != userIds.Count)
        {
            return ApplicationResult<ConversationDetailResponse>.Failure(new ApplicationError(
                ApplicationErrorType.Validation, "One or more users were not found or are inactive.", "userIds"));
        }

        var existingRows = await _context.ConversationParticipants
            .Where(participant => participant.ConversationId == conversationId && userIds.Contains(participant.UserId))
            .ToListAsync(cancellationToken);

        if (existingRows.Any(participant => participant.IsActive))
        {
            return ApplicationResult<ConversationDetailResponse>.Failure(new ApplicationError(
                ApplicationErrorType.Conflict, "One or more users are already in this conversation."));
        }

        var now = DateTime.UtcNow;

        foreach (var userId in userIds)
        {
            var rejoining = existingRows.FirstOrDefault(participant => participant.UserId == userId);

            if (rejoining is not null)
            {
                rejoining.IsActive = true;
                rejoining.JoinedAt = now;
                rejoining.LeftAt = null;
                rejoining.UpdatedAt = now;
                rejoining.UpdatedBy = currentUserId;
            }
            else
            {
                _context.ConversationParticipants.Add(new ConversationParticipant
                {
                    ConversationId = conversationId,
                    UserId = userId,
                    JoinedAt = now,
                    IsActive = true,
                    CreatedBy = currentUserId
                });
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        var detail = await _context.Conversations
            .AsNoTracking()
            .Where(conversation => conversation.Id == conversationId)
            .Select(ConversationProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ConversationDetailResponse>.Success(detail);
    }
}

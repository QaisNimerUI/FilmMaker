namespace FilmMaker.Application.Features.Conversations.Common;

public sealed record ConversationParticipantResponse(
    long UserId,
    string Email,
    string Role,
    DateTime JoinedAt);

/// <summary>Row shape for the "my conversations" list.</summary>
public sealed record ConversationSummaryResponse(
    long Id,
    IReadOnlyList<ConversationParticipantResponse> Participants,
    string? LastMessagePreview,
    DateTime? LastMessageAt,
    int UnreadCount,
    bool IsActive,
    DateTime CreatedAt);

public sealed record ConversationDetailResponse(
    long Id,
    IReadOnlyList<ConversationParticipantResponse> Participants,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public sealed record MessageResponse(
    long Id,
    long ConversationId,
    long SenderUserId,
    string SenderEmail,
    string Content,
    DateTime SentAt,
    bool IsRead);

/// <summary>Returned by leave / mark-all-read style endpoints where only an outcome is needed.</summary>
public sealed record ConversationStateResponse(string Message, long Id);

using System.Security.Claims;
using FilmMaker.Application.Abstractions.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.API.Realtime;

/// <summary>
/// Real-time channel for chat. Message history and persistence stay on the REST endpoints; this
/// hub only pushes live events. Server -> client events: <c>ReceiveMessage</c>,
/// <c>MessagesRead</c>, <c>UserTyping</c>. Client -> server: <see cref="Typing"/>.
/// </summary>
[Authorize]
public sealed class ChatHub : Hub
{
    private readonly IFilmMakerDbContext _context;

    public ChatHub(IFilmMakerDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// The caller signals they are typing in a conversation; every other active participant gets a
    /// <c>UserTyping</c> event. Ephemeral - nothing is stored. Ignored if the caller is not an
    /// active participant.
    /// </summary>
    public async Task Typing(long conversationId)
    {
        if (!TryGetUserId(out var userId))
        {
            return;
        }

        var isParticipant = await _context.ConversationParticipants
            .AsNoTracking()
            .AnyAsync(participant => participant.ConversationId == conversationId
                && participant.UserId == userId
                && participant.IsActive);

        if (!isParticipant)
        {
            return;
        }

        var otherUserIds = await _context.ConversationParticipants
            .AsNoTracking()
            .Where(participant => participant.ConversationId == conversationId
                && participant.IsActive
                && participant.UserId != userId)
            .Select(participant => participant.UserId.ToString())
            .ToListAsync();

        if (otherUserIds.Count > 0)
        {
            await Clients.Users(otherUserIds).SendAsync("UserTyping", new { conversationId, userId });
        }
    }

    private bool TryGetUserId(out long userId)
    {
        var raw = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? Context.User?.FindFirstValue("sub");

        return long.TryParse(raw, out userId);
    }
}

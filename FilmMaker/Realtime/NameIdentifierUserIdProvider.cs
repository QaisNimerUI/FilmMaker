using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;

namespace FilmMaker.API.Realtime;

/// <summary>
/// Makes SignalR's <c>Context.UserIdentifier</c> (and <c>Clients.User(id)</c>) resolve to the
/// numeric user id from the JWT, regardless of inbound claim-type mapping.
/// </summary>
public sealed class NameIdentifierUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection)
    {
        return connection.User?.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? connection.User?.FindFirstValue("sub");
    }
}

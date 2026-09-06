using FilmMaker.Application.Features.Conversations.Common;
using FilmMaker.Application.Features.Conversations.Messages.GetForConversation;
using FilmMaker.Application.Features.Conversations.Messages.MarkAllRead;
using FilmMaker.Application.Features.Conversations.Messages.MarkRead;
using FilmMaker.Application.Features.Conversations.Messages.Send;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers;

[ApiController]
[Authorize]
[Route("api/conversations/{conversationId:long}/messages")]
public sealed class ConversationMessagesController : ControllerBase
{
    private readonly SendMessageUseCase _send;
    private readonly GetConversationMessagesUseCase _getForConversation;
    private readonly MarkMessageReadUseCase _markRead;
    private readonly MarkAllMessagesReadUseCase _markAllRead;

    public ConversationMessagesController(
        SendMessageUseCase send,
        GetConversationMessagesUseCase getForConversation,
        MarkMessageReadUseCase markRead,
        MarkAllMessagesReadUseCase markAllRead)
    {
        _send = send;
        _getForConversation = getForConversation;
        _markRead = markRead;
        _markAllRead = markAllRead;
    }

    [HttpPost]
    public async Task<ActionResult<MessageResponse>> Send(
        long conversationId,
        SendMessageRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _send.ExecuteAsync(conversationId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MessageResponse>>> GetForConversation(
        long conversationId,
        CancellationToken cancellationToken)
    {
        var result = await _getForConversation.ExecuteAsync(conversationId, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{messageId:long}/read")]
    public async Task<ActionResult<MessageResponse>> MarkRead(
        long conversationId,
        long messageId,
        CancellationToken cancellationToken)
    {
        var result = await _markRead.ExecuteAsync(conversationId, messageId, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("read-all")]
    public async Task<ActionResult<ConversationStateResponse>> MarkAllRead(
        long conversationId,
        CancellationToken cancellationToken)
    {
        var result = await _markAllRead.ExecuteAsync(conversationId, cancellationToken);

        return this.ToActionResult(result);
    }
}

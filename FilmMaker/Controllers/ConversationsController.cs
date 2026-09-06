using FilmMaker.Application.Features.Conversations.AddParticipants;
using FilmMaker.Application.Features.Conversations.Common;
using FilmMaker.Application.Features.Conversations.Create;
using FilmMaker.Application.Features.Conversations.GetById;
using FilmMaker.Application.Features.Conversations.GetMine;
using FilmMaker.Application.Features.Conversations.Leave;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers;

[ApiController]
[Authorize]
[Route("api/conversations")]
public sealed class ConversationsController : ControllerBase
{
    private readonly CreateConversationUseCase _create;
    private readonly GetMyConversationsUseCase _getMine;
    private readonly GetConversationByIdUseCase _getById;
    private readonly AddParticipantsUseCase _addParticipants;
    private readonly LeaveConversationUseCase _leave;

    public ConversationsController(
        CreateConversationUseCase create,
        GetMyConversationsUseCase getMine,
        GetConversationByIdUseCase getById,
        AddParticipantsUseCase addParticipants,
        LeaveConversationUseCase leave)
    {
        _create = create;
        _getMine = getMine;
        _getById = getById;
        _addParticipants = addParticipants;
        _leave = leave;
    }

    [HttpPost]
    public async Task<ActionResult<ConversationDetailResponse>> Create(
        CreateConversationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _create.ExecuteAsync(request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ConversationSummaryResponse>>> GetMine(
        CancellationToken cancellationToken)
    {
        var result = await _getMine.ExecuteAsync(cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ConversationDetailResponse>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/participants")]
    public async Task<ActionResult<ConversationDetailResponse>> AddParticipants(
        long id,
        AddParticipantsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _addParticipants.ExecuteAsync(id, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/leave")]
    public async Task<ActionResult<ConversationStateResponse>> Leave(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _leave.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }
}

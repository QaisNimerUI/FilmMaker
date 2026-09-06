using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Admin.ModerationActions.Common;
using FilmMaker.Application.Features.Admin.ModerationActions.Create;
using FilmMaker.Application.Features.Admin.ModerationActions.GetAll;
using FilmMaker.Application.Features.Admin.ModerationActions.GetById;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.Admin;

[ApiController]
[Authorize(Roles = UserRoles.Admin)]
[Route("api/admin/moderation-actions")]
public sealed class AdminModerationActionsController : ControllerBase
{
    private readonly CreateModerationActionUseCase _create;
    private readonly GetModerationActionsUseCase _getAll;
    private readonly GetModerationActionByIdUseCase _getById;

    public AdminModerationActionsController(
        CreateModerationActionUseCase create,
        GetModerationActionsUseCase getAll,
        GetModerationActionByIdUseCase getById)
    {
        _create = create;
        _getAll = getAll;
        _getById = getById;
    }

    [HttpPost]
    public async Task<ActionResult<ModerationActionResponse>> Create(
        CreateModerationActionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _create.ExecuteAsync(request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ModerationActionSummaryResponse>>> GetAll(
        [FromQuery] string? targetEntityType,
        [FromQuery] long? targetEntityId,
        [FromQuery] string? actionType,
        CancellationToken cancellationToken)
    {
        var result = await _getAll.ExecuteAsync(targetEntityType, targetEntityId, actionType, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ModerationActionResponse>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }
}

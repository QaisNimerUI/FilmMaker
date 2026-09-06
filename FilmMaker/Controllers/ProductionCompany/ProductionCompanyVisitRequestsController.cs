using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ProductionCompany.VisitRequests.Common;
using FilmMaker.Application.Features.ProductionCompany.VisitRequests.Create;
using FilmMaker.Application.Features.ProductionCompany.VisitRequests.GetById;
using FilmMaker.Application.Features.ProductionCompany.VisitRequests.GetMine;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.ProductionCompany;

[ApiController]
[Authorize(Roles = UserRoles.ProductionCompany)]
[Route("api/production-company")]
public sealed class ProductionCompanyVisitRequestsController : ControllerBase
{
    private readonly CreateVisitRequestUseCase _createVisitRequest;
    private readonly GetMyVisitRequestsUseCase _getMyVisitRequests;
    private readonly GetMyVisitRequestByIdUseCase _getMyVisitRequestById;

    public ProductionCompanyVisitRequestsController(
        CreateVisitRequestUseCase createVisitRequest,
        GetMyVisitRequestsUseCase getMyVisitRequests,
        GetMyVisitRequestByIdUseCase getMyVisitRequestById)
    {
        _createVisitRequest = createVisitRequest;
        _getMyVisitRequests = getMyVisitRequests;
        _getMyVisitRequestById = getMyVisitRequestById;
    }

    [HttpPost("projects/{projectId:long}/visit-requests")]
    public async Task<ActionResult<VisitRequestResponse>> CreateVisitRequest(
        long projectId,
        CreateVisitRequestRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createVisitRequest.ExecuteAsync(projectId, request, cancellationToken);

        if (!result.IsSuccess)
        {
            return this.ToActionResult(result);
        }

        return CreatedAtAction(nameof(GetVisitRequest), new { id = result.Value!.Id }, result.Value);
    }

    [HttpGet("visit-requests")]
    public async Task<ActionResult<IReadOnlyList<VisitRequestSummaryResponse>>> GetMyVisitRequests(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getMyVisitRequests.ExecuteAsync(status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("visit-requests/{id:long}")]
    public async Task<ActionResult<VisitRequestResponse>> GetVisitRequest(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getMyVisitRequestById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }
}

using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ServiceProviderRequests.Common;
using FilmMaker.Application.Features.ServiceProviderRequests.GetIncoming;
using FilmMaker.Application.Features.ServiceProviderRequests.GetIncomingById;
using FilmMaker.Application.Features.ServiceProviderRequests.Respond;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.ServiceProvider;

[ApiController]
[Authorize(Roles = UserRoles.ServiceProvider)]
[Route("api/service-provider/requests")]
public sealed class ServiceProviderRequestsController : ControllerBase
{
    private readonly GetIncomingServiceProviderRequestsUseCase _getIncoming;
    private readonly GetIncomingServiceProviderRequestByIdUseCase _getById;
    private readonly RespondToServiceProviderRequestUseCase _respond;

    public ServiceProviderRequestsController(
        GetIncomingServiceProviderRequestsUseCase getIncoming,
        GetIncomingServiceProviderRequestByIdUseCase getById,
        RespondToServiceProviderRequestUseCase respond)
    {
        _getIncoming = getIncoming;
        _getById = getById;
        _respond = respond;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ServiceProviderRequestSummaryResponse>>> GetIncoming(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getIncoming.ExecuteAsync(status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ServiceProviderRequestResponse>> GetRequest(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/accept")]
    public async Task<ActionResult<ServiceProviderRequestResponse>> Accept(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _respond.ExecuteAsync(id, ServiceProviderRequestDecision.Accept, null, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/reject")]
    public async Task<ActionResult<ServiceProviderRequestResponse>> Reject(
        long id,
        RejectServiceProviderRequestRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await _respond.ExecuteAsync(
            id, ServiceProviderRequestDecision.Reject, request?.RejectionReason, cancellationToken);

        return this.ToActionResult(result);
    }
}

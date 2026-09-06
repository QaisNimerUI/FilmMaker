using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ServiceProviderRequests.Cancel;
using FilmMaker.Application.Features.ServiceProviderRequests.Common;
using FilmMaker.Application.Features.ServiceProviderRequests.GetForServiceRequest;
using FilmMaker.Application.Features.ServiceProviderRequests.Send;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers;

/// <summary>
/// Buyer side of the provider-request chain. One controller for both buyer roles - the check is
/// "did you create this service request", which is role-agnostic.
/// </summary>
[ApiController]
[Authorize(Roles = UserRoles.ProductionCompany + "," + UserRoles.LocationManager)]
[Route("api/service-requests/{serviceRequestId:long}/provider-requests")]
public sealed class ServiceRequestProviderRequestsController : ControllerBase
{
    private readonly SendServiceProviderRequestUseCase _send;
    private readonly GetServiceProviderRequestsForServiceRequestUseCase _getForServiceRequest;
    private readonly CancelServiceProviderRequestUseCase _cancel;

    public ServiceRequestProviderRequestsController(
        SendServiceProviderRequestUseCase send,
        GetServiceProviderRequestsForServiceRequestUseCase getForServiceRequest,
        CancelServiceProviderRequestUseCase cancel)
    {
        _send = send;
        _getForServiceRequest = getForServiceRequest;
        _cancel = cancel;
    }

    [HttpPost]
    public async Task<ActionResult<ServiceProviderRequestResponse>> Send(
        long serviceRequestId,
        SendServiceProviderRequestRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _send.ExecuteAsync(serviceRequestId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ServiceProviderRequestSummaryResponse>>> GetForServiceRequest(
        long serviceRequestId,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getForServiceRequest.ExecuteAsync(serviceRequestId, status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/cancel")]
    public async Task<ActionResult<ServiceProviderRequestStateResponse>> Cancel(
        long serviceRequestId,
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _cancel.ExecuteAsync(serviceRequestId, id, cancellationToken);

        return this.ToActionResult(result);
    }
}

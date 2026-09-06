using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ProductionCompany.ServiceRequests.Cancel;
using FilmMaker.Application.Features.ProductionCompany.ServiceRequests.Common;
using FilmMaker.Application.Features.ProductionCompany.ServiceRequests.Create;
using FilmMaker.Application.Features.ProductionCompany.ServiceRequests.GetById;
using FilmMaker.Application.Features.ProductionCompany.ServiceRequests.GetMine;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.ProductionCompany;

[ApiController]
[Authorize(Roles = UserRoles.ProductionCompany)]
[Route("api/production-company")]
public sealed class ProductionCompanyServiceRequestsController : ControllerBase
{
    private readonly CreateServiceRequestUseCase _createServiceRequest;
    private readonly GetMyServiceRequestsUseCase _getMyServiceRequests;
    private readonly GetMyServiceRequestByIdUseCase _getMyServiceRequestById;
    private readonly CancelServiceRequestUseCase _cancelServiceRequest;

    public ProductionCompanyServiceRequestsController(
        CreateServiceRequestUseCase createServiceRequest,
        GetMyServiceRequestsUseCase getMyServiceRequests,
        GetMyServiceRequestByIdUseCase getMyServiceRequestById,
        CancelServiceRequestUseCase cancelServiceRequest)
    {
        _createServiceRequest = createServiceRequest;
        _getMyServiceRequests = getMyServiceRequests;
        _getMyServiceRequestById = getMyServiceRequestById;
        _cancelServiceRequest = cancelServiceRequest;
    }

    [HttpPost("projects/{projectId:long}/service-requests")]
    public async Task<ActionResult<ServiceRequestResponse>> CreateServiceRequest(
        long projectId,
        CreateServiceRequestRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createServiceRequest.ExecuteAsync(projectId, request, cancellationToken);

        if (!result.IsSuccess)
        {
            return this.ToActionResult(result);
        }

        return CreatedAtAction(nameof(GetServiceRequest), new { id = result.Value!.Id }, result.Value);
    }

    [HttpGet("service-requests")]
    public async Task<ActionResult<IReadOnlyList<ServiceRequestSummaryResponse>>> GetMyServiceRequests(
        [FromQuery] long? projectId,
        CancellationToken cancellationToken)
    {
        var result = await _getMyServiceRequests.ExecuteAsync(projectId, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("service-requests/{id:long}")]
    public async Task<ActionResult<ServiceRequestResponse>> GetServiceRequest(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getMyServiceRequestById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("service-requests/{id:long}/cancel")]
    public async Task<ActionResult<ServiceRequestStateResponse>> CancelServiceRequest(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _cancelServiceRequest.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }
}

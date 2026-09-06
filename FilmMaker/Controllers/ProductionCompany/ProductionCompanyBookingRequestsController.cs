using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ProductionCompany.BookingRequests.Common;
using FilmMaker.Application.Features.ProductionCompany.BookingRequests.Create;
using FilmMaker.Application.Features.ProductionCompany.BookingRequests.GetById;
using FilmMaker.Application.Features.ProductionCompany.BookingRequests.GetMine;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.ProductionCompany;

[ApiController]
[Authorize(Roles = UserRoles.ProductionCompany)]
[Route("api/production-company")]
public sealed class ProductionCompanyBookingRequestsController : ControllerBase
{
    private readonly CreateBookingRequestUseCase _createBookingRequest;
    private readonly GetMyBookingRequestsUseCase _getMyBookingRequests;
    private readonly GetMyBookingRequestByIdUseCase _getMyBookingRequestById;

    public ProductionCompanyBookingRequestsController(
        CreateBookingRequestUseCase createBookingRequest,
        GetMyBookingRequestsUseCase getMyBookingRequests,
        GetMyBookingRequestByIdUseCase getMyBookingRequestById)
    {
        _createBookingRequest = createBookingRequest;
        _getMyBookingRequests = getMyBookingRequests;
        _getMyBookingRequestById = getMyBookingRequestById;
    }

    [HttpPost("projects/{projectId:long}/booking-requests")]
    public async Task<ActionResult<BookingRequestResponse>> CreateBookingRequest(
        long projectId,
        CreateBookingRequestRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createBookingRequest.ExecuteAsync(projectId, request, cancellationToken);

        if (!result.IsSuccess)
        {
            return this.ToActionResult(result);
        }

        return CreatedAtAction(nameof(GetBookingRequest), new { id = result.Value!.Id }, result.Value);
    }

    [HttpGet("booking-requests")]
    public async Task<ActionResult<IReadOnlyList<BookingRequestSummaryResponse>>> GetMyBookingRequests(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getMyBookingRequests.ExecuteAsync(status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("booking-requests/{id:long}")]
    public async Task<ActionResult<BookingRequestResponse>> GetBookingRequest(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getMyBookingRequestById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }
}

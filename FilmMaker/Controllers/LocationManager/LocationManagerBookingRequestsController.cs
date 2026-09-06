using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.BookingRequests.Create;
using FilmMaker.Application.Features.LocationManager.BookingRequests.GetForProject;
using FilmMaker.Application.Features.LocationManager.BookingRequests.GetMine;
using FilmMaker.Application.Features.ProductionCompany.BookingRequests.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationManager;

[ApiController]
[Authorize(Roles = UserRoles.LocationManager)]
[Route("api/location-manager")]
public sealed class LocationManagerBookingRequestsController : ControllerBase
{
    private readonly CreateBookingRequestForProjectUseCase _createForProject;
    private readonly GetProjectBookingRequestsUseCase _getForProject;
    private readonly GetMyBookingRequestsUseCase _getMine;

    public LocationManagerBookingRequestsController(
        CreateBookingRequestForProjectUseCase createForProject,
        GetProjectBookingRequestsUseCase getForProject,
        GetMyBookingRequestsUseCase getMine)
    {
        _createForProject = createForProject;
        _getForProject = getForProject;
        _getMine = getMine;
    }

    [HttpPost("projects/{projectId:long}/booking-requests")]
    public async Task<ActionResult<BookingRequestResponse>> CreateForProject(
        long projectId,
        CreateBookingRequestForProjectRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createForProject.ExecuteAsync(projectId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("projects/{projectId:long}/booking-requests")]
    public async Task<ActionResult<IReadOnlyList<BookingRequestSummaryResponse>>> GetForProject(
        long projectId,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getForProject.ExecuteAsync(projectId, status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("booking-requests")]
    public async Task<ActionResult<IReadOnlyList<BookingRequestSummaryResponse>>> GetMine(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getMine.ExecuteAsync(status, cancellationToken);

        return this.ToActionResult(result);
    }
}

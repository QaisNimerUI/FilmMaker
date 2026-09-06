using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Assignments.Common;
using FilmMaker.Application.Features.LocationManager.Assignments.GetById;
using FilmMaker.Application.Features.LocationManager.Assignments.GetMine;
using FilmMaker.Application.Features.LocationManager.Assignments.GetProject;
using FilmMaker.Application.Features.LocationManager.Assignments.Respond;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationManager;

[ApiController]
[Authorize(Roles = UserRoles.LocationManager)]
[Route("api/location-manager/assignments")]
public sealed class LocationManagerAssignmentsController : ControllerBase
{
    private readonly GetMyAssignmentsUseCase _getMyAssignments;
    private readonly GetMyAssignmentByIdUseCase _getMyAssignmentById;
    private readonly GetAssignedProjectUseCase _getAssignedProject;
    private readonly RespondToAssignmentUseCase _respond;

    public LocationManagerAssignmentsController(
        GetMyAssignmentsUseCase getMyAssignments,
        GetMyAssignmentByIdUseCase getMyAssignmentById,
        GetAssignedProjectUseCase getAssignedProject,
        RespondToAssignmentUseCase respond)
    {
        _getMyAssignments = getMyAssignments;
        _getMyAssignmentById = getMyAssignmentById;
        _getAssignedProject = getAssignedProject;
        _respond = respond;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LocationManagerAssignmentSummaryResponse>>> GetMyAssignments(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getMyAssignments.ExecuteAsync(status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<LocationManagerAssignmentResponse>> GetAssignment(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getMyAssignmentById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{id:long}/project")]
    public async Task<ActionResult<AssignedProjectResponse>> GetAssignedProject(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getAssignedProject.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/accept")]
    public async Task<ActionResult<LocationManagerAssignmentResponse>> Accept(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _respond.ExecuteAsync(id, AssignmentDecision.Accept, null, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/reject")]
    public async Task<ActionResult<LocationManagerAssignmentResponse>> Reject(
        long id,
        RejectAssignmentRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await _respond.ExecuteAsync(id, AssignmentDecision.Reject, request?.RejectionReason, cancellationToken);

        return this.ToActionResult(result);
    }
}

using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Assign;
using FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Cancel;
using FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Common;
using FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.End;
using FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.GetById;
using FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.GetMine;
using FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Reassign;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.ProductionCompany;

[ApiController]
[Authorize(Roles = UserRoles.ProductionCompany)]
[Route("api/production-company")]
public sealed class ProductionCompanyAssignmentsController : ControllerBase
{
    private readonly AssignProjectToLocationManagerUseCase _assignProject;
    private readonly GetMyAssignmentsUseCase _getMyAssignments;
    private readonly GetMyAssignmentByIdUseCase _getMyAssignmentById;
    private readonly CancelAssignmentUseCase _cancelAssignment;
    private readonly EndAssignmentUseCase _endAssignment;
    private readonly ReassignProjectUseCase _reassignProject;

    public ProductionCompanyAssignmentsController(
        AssignProjectToLocationManagerUseCase assignProject,
        GetMyAssignmentsUseCase getMyAssignments,
        GetMyAssignmentByIdUseCase getMyAssignmentById,
        CancelAssignmentUseCase cancelAssignment,
        EndAssignmentUseCase endAssignment,
        ReassignProjectUseCase reassignProject)
    {
        _assignProject = assignProject;
        _getMyAssignments = getMyAssignments;
        _getMyAssignmentById = getMyAssignmentById;
        _cancelAssignment = cancelAssignment;
        _endAssignment = endAssignment;
        _reassignProject = reassignProject;
    }

    [HttpPost("projects/{projectId:long}/assignments")]
    public async Task<ActionResult<ProjectAssignmentResponse>> AssignProject(
        long projectId,
        AssignProjectRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _assignProject.ExecuteAsync(projectId, request, cancellationToken);

        if (!result.IsSuccess)
        {
            return this.ToActionResult(result);
        }

        return CreatedAtAction(nameof(GetAssignment), new { id = result.Value!.Id }, result.Value);
    }

    [HttpGet("assignments")]
    public async Task<ActionResult<IReadOnlyList<ProjectAssignmentSummaryResponse>>> GetMyAssignments(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _getMyAssignments.ExecuteAsync(status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("assignments/{id:long}")]
    public async Task<ActionResult<ProjectAssignmentResponse>> GetAssignment(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getMyAssignmentById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("assignments/{id:long}/cancel")]
    public async Task<ActionResult<ProjectAssignmentResponse>> CancelAssignment(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _cancelAssignment.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("assignments/{id:long}/end")]
    public async Task<ActionResult<ProjectAssignmentResponse>> EndAssignment(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _endAssignment.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("assignments/{id:long}/reassign")]
    public async Task<ActionResult<ProjectAssignmentResponse>> ReassignProject(
        long id,
        AssignProjectRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _reassignProject.ExecuteAsync(id, request, cancellationToken);

        return this.ToActionResult(result);
    }
}

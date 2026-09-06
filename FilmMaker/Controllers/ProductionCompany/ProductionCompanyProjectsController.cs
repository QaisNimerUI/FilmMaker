using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ProductionCompany.Projects.Archive;
using FilmMaker.Application.Features.ProductionCompany.Projects.Common;
using FilmMaker.Application.Features.ProductionCompany.Projects.Create;
using FilmMaker.Application.Features.ProductionCompany.Projects.GetById;
using FilmMaker.Application.Features.ProductionCompany.Projects.GetMine;
using FilmMaker.Application.Features.ProductionCompany.Projects.Restore;
using FilmMaker.Application.Features.ProductionCompany.Projects.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.ProductionCompany;

[ApiController]
[Authorize(Roles = UserRoles.ProductionCompany)]
[Route("api/production-company/projects")]
public sealed class ProductionCompanyProjectsController : ControllerBase
{
    private readonly CreateProjectUseCase _createProject;
    private readonly UpdateProjectUseCase _updateProject;
    private readonly ArchiveProjectUseCase _archiveProject;
    private readonly RestoreProjectUseCase _restoreProject;
    private readonly GetMyProjectsUseCase _getMyProjects;
    private readonly GetMyProjectByIdUseCase _getMyProjectById;

    public ProductionCompanyProjectsController(
        CreateProjectUseCase createProject,
        UpdateProjectUseCase updateProject,
        ArchiveProjectUseCase archiveProject,
        RestoreProjectUseCase restoreProject,
        GetMyProjectsUseCase getMyProjects,
        GetMyProjectByIdUseCase getMyProjectById)
    {
        _createProject = createProject;
        _updateProject = updateProject;
        _archiveProject = archiveProject;
        _restoreProject = restoreProject;
        _getMyProjects = getMyProjects;
        _getMyProjectById = getMyProjectById;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProjectSummaryResponse>>> GetMyProjects(
        [FromQuery] ProjectListStatus status = ProjectListStatus.Active,
        CancellationToken cancellationToken = default)
    {
        var result = await _getMyProjects.ExecuteAsync(status, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ProjectDetailResponse>> GetProject(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _getMyProjectById.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<ProjectResponse>> CreateProject(
        CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createProject.ExecuteAsync(request, cancellationToken);

        if (!result.IsSuccess)
        {
            return this.ToActionResult(result);
        }

        return CreatedAtAction(nameof(GetProject), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<ProjectResponse>> UpdateProject(
        long id,
        UpdateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _updateProject.ExecuteAsync(id, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/archive")]
    public async Task<ActionResult<ProjectStateResponse>> ArchiveProject(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _archiveProject.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost("{id:long}/restore")]
    public async Task<ActionResult<ProjectStateResponse>> RestoreProject(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _restoreProject.ExecuteAsync(id, cancellationToken);

        return this.ToActionResult(result);
    }
}

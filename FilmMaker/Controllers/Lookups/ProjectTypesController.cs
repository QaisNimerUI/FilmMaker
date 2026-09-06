using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Lookups.Common;
using FilmMaker.Application.Features.Lookups.ProjectTypes.Common;
using FilmMaker.Application.Features.Lookups.ProjectTypes.Create;
using FilmMaker.Application.Features.Lookups.ProjectTypes.Deactivate;
using FilmMaker.Application.Features.Lookups.ProjectTypes.GetAll;
using FilmMaker.Application.Features.Lookups.ProjectTypes.GetById;
using FilmMaker.Application.Features.Lookups.ProjectTypes.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.Lookups;

[ApiController]
[Route("api/lookups/project-types")]
public sealed class ProjectTypesController : ControllerBase
{
    private readonly GetProjectTypesUseCase _getProjectTypes;
    private readonly GetProjectTypeByIdUseCase _getProjectTypeById;
    private readonly CreateProjectTypeUseCase _createProjectType;
    private readonly UpdateProjectTypeUseCase _updateProjectType;
    private readonly DeactivateProjectTypeUseCase _deactivateProjectType;

    public ProjectTypesController(
        GetProjectTypesUseCase getProjectTypes,
        GetProjectTypeByIdUseCase getProjectTypeById,
        CreateProjectTypeUseCase createProjectType,
        UpdateProjectTypeUseCase updateProjectType,
        DeactivateProjectTypeUseCase deactivateProjectType)
    {
        _getProjectTypes = getProjectTypes;
        _getProjectTypeById = getProjectTypeById;
        _createProjectType = createProjectType;
        _updateProjectType = updateProjectType;
        _deactivateProjectType = deactivateProjectType;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<ProjectTypeResponse>>> GetProjectTypes(
        CancellationToken cancellationToken)
    {
        var projectTypes = await _getProjectTypes.ExecuteAsync(cancellationToken);

        return Ok(projectTypes);
    }

    [HttpGet("{id:long}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProjectTypeResponse>> GetProjectType(
        long id,
        CancellationToken cancellationToken)
    {
        var projectType = await _getProjectTypeById.ExecuteAsync(id, cancellationToken);

        return projectType is null ? NotFound() : Ok(projectType);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<ProjectTypeResponse>> CreateProjectType(
        CreateProjectTypeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createProjectType.ExecuteAsync(request, cancellationToken);

        if (!result.IsSuccess)
        {
            return ToActionResult(result);
        }

        return CreatedAtAction(
            nameof(GetProjectType),
            new { id = result.Value!.Id },
            result.Value);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<ProjectTypeResponse>> UpdateProjectType(
        long id,
        UpdateProjectTypeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _updateProjectType.ExecuteAsync(id, request, cancellationToken);

        return ToActionResult(result);
    }

    [HttpDelete("{id:long}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<LookupDeactivatedResponse>> DeactivateProjectType(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _deactivateProjectType.ExecuteAsync(id, cancellationToken);

        return ToActionResult(result);
    }

    private ActionResult<T> ToActionResult<T>(ApplicationResult<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        var firstError = result.Errors[0];

        return firstError.Type switch
        {
            ApplicationErrorType.Conflict => Conflict(new { firstError.Message }),
            ApplicationErrorType.NotFound => NotFound(new { firstError.Message }),
            ApplicationErrorType.Validation => ToValidationProblem(result.Errors),
            _ => BadRequest(new { firstError.Message })
        };
    }

    private ActionResult ToValidationProblem(IReadOnlyList<ApplicationError> errors)
    {
        foreach (var error in errors)
        {
            ModelState.AddModelError(error.Field ?? string.Empty, error.Message);
        }

        return ValidationProblem(ModelState);
    }
}

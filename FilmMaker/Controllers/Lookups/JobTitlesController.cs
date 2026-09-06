using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Lookups.Common;
using FilmMaker.Application.Features.Lookups.JobTitles.Common;
using FilmMaker.Application.Features.Lookups.JobTitles.Create;
using FilmMaker.Application.Features.Lookups.JobTitles.Deactivate;
using FilmMaker.Application.Features.Lookups.JobTitles.GetAll;
using FilmMaker.Application.Features.Lookups.JobTitles.GetById;
using FilmMaker.Application.Features.Lookups.JobTitles.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.Lookups;

[ApiController]
[Route("api/lookups/job-titles")]
public sealed class JobTitlesController : ControllerBase
{
    private readonly GetJobTitlesUseCase _getJobTitles;
    private readonly GetJobTitleByIdUseCase _getJobTitleById;
    private readonly CreateJobTitleUseCase _createJobTitle;
    private readonly UpdateJobTitleUseCase _updateJobTitle;
    private readonly DeactivateJobTitleUseCase _deactivateJobTitle;

    public JobTitlesController(
        GetJobTitlesUseCase getJobTitles,
        GetJobTitleByIdUseCase getJobTitleById,
        CreateJobTitleUseCase createJobTitle,
        UpdateJobTitleUseCase updateJobTitle,
        DeactivateJobTitleUseCase deactivateJobTitle)
    {
        _getJobTitles = getJobTitles;
        _getJobTitleById = getJobTitleById;
        _createJobTitle = createJobTitle;
        _updateJobTitle = updateJobTitle;
        _deactivateJobTitle = deactivateJobTitle;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<JobTitleResponse>>> GetJobTitles(
        CancellationToken cancellationToken)
    {
        var jobTitles = await _getJobTitles.ExecuteAsync(cancellationToken);

        return Ok(jobTitles);
    }

    [HttpGet("{id:long}")]
    [AllowAnonymous]
    public async Task<ActionResult<JobTitleResponse>> GetJobTitle(
        long id,
        CancellationToken cancellationToken)
    {
        var jobTitle = await _getJobTitleById.ExecuteAsync(id, cancellationToken);

        return jobTitle is null ? NotFound() : Ok(jobTitle);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<JobTitleResponse>> CreateJobTitle(
        CreateJobTitleRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createJobTitle.ExecuteAsync(request, cancellationToken);

        if (!result.IsSuccess)
        {
            return ToActionResult(result);
        }

        return CreatedAtAction(
            nameof(GetJobTitle),
            new { id = result.Value!.Id },
            result.Value);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<JobTitleResponse>> UpdateJobTitle(
        long id,
        UpdateJobTitleRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _updateJobTitle.ExecuteAsync(id, request, cancellationToken);

        return ToActionResult(result);
    }

    [HttpDelete("{id:long}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<LookupDeactivatedResponse>> DeactivateJobTitle(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _deactivateJobTitle.ExecuteAsync(id, cancellationToken);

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

using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.VerificationRequests.Submit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.VerificationRequests;

[ApiController]
[Authorize]
[Route("api/verification-requests")]
public sealed class VerificationRequestsController : ControllerBase
{
    private readonly SubmitVerificationRequestUseCase _submitVerificationRequest;

    public VerificationRequestsController(
        SubmitVerificationRequestUseCase submitVerificationRequest)
    {
        _submitVerificationRequest = submitVerificationRequest;
    }

    [HttpPost("submit")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<VerificationRequestSubmittedResponse>> SubmitVerificationRequest(
        [FromForm] SubmitVerificationRequestFormRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _submitVerificationRequest.ExecuteAsync(
            new SubmitVerificationRequestRequest(
                ToAssetFile(request.IdentityDocumentFile),
                ToAssetFile(request.IbanDocumentFile)),
            cancellationToken);

        return ToActionResult(result);
    }

    private static AssetFile? ToAssetFile(IFormFile? file)
    {
        if (file is null)
        {
            return null;
        }

        return new AssetFile(
            file.OpenReadStream(),
            file.FileName,
            file.ContentType,
            file.Length);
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
            ApplicationErrorType.Unauthorized => Unauthorized(new { message = firstError.Message }),
            ApplicationErrorType.Forbidden => StatusCode(StatusCodes.Status403Forbidden, new { message = firstError.Message }),
            ApplicationErrorType.Conflict => Conflict(new { message = firstError.Message }),
            ApplicationErrorType.NotFound => NotFound(new { message = firstError.Message }),
            ApplicationErrorType.Validation => ToValidationProblem(result.Errors),
            _ => BadRequest(new { message = firstError.Message })
        };
    }

    private ActionResult ToValidationProblem(IReadOnlyList<ApplicationError> errors)
    {
        var validationErrors = errors
            .GroupBy(error => error.Field ?? string.Empty)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.Message).ToArray());

        return BadRequest(new
        {
            message = "Validation failed.",
            errors = validationErrors
        });
    }
}

public sealed class SubmitVerificationRequestFormRequest
{
    public IFormFile? IdentityDocumentFile { get; init; }

    public IFormFile? IbanDocumentFile { get; init; }
}

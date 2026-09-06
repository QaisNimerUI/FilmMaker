using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Admin.VerificationRequests.Approve;
using FilmMaker.Application.Features.Admin.VerificationRequests.Common;
using FilmMaker.Application.Features.Admin.VerificationRequests.GetPending;
using FilmMaker.Application.Features.Admin.VerificationRequests.Reject;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.Admin;

[ApiController]
[Authorize(Roles = UserRoles.Admin)]
[Route("api/admin/verification-requests")]
public sealed class AdminVerificationRequestsController : ControllerBase
{
    private readonly GetPendingVerificationRequestsUseCase _getPendingVerificationRequests;
    private readonly ApproveVerificationRequestUseCase _approveVerificationRequest;
    private readonly RejectVerificationRequestUseCase _rejectVerificationRequest;

    public AdminVerificationRequestsController(
        GetPendingVerificationRequestsUseCase getPendingVerificationRequests,
        ApproveVerificationRequestUseCase approveVerificationRequest,
        RejectVerificationRequestUseCase rejectVerificationRequest)
    {
        _getPendingVerificationRequests = getPendingVerificationRequests;
        _approveVerificationRequest = approveVerificationRequest;
        _rejectVerificationRequest = rejectVerificationRequest;
    }

    [HttpGet("pending")]
    public async Task<ActionResult<IReadOnlyList<PendingVerificationRequestResponse>>> GetPending(
        CancellationToken cancellationToken)
    {
        var result = await _getPendingVerificationRequests.ExecuteAsync(cancellationToken);

        return ToActionResult(result);
    }

    [HttpPost("{id:long}/approve")]
    public async Task<ActionResult<VerificationRequestReviewResponse>> Approve(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _approveVerificationRequest.ExecuteAsync(id, cancellationToken);

        return ToActionResult(result);
    }

    [HttpPost("{id:long}/reject")]
    public async Task<ActionResult<VerificationRequestReviewResponse>> Reject(
        long id,
        RejectVerificationRequestRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _rejectVerificationRequest.ExecuteAsync(id, request, cancellationToken);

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

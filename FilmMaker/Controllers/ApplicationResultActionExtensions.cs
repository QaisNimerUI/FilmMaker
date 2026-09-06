using FilmMaker.Application.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers;

/// <summary>
/// Maps an <see cref="ApplicationResult{T}"/> returned by an Application use case onto an HTTP
/// response. New controllers use this shared helper instead of a per-controller copy of the switch.
/// </summary>
internal static class ApplicationResultActionExtensions
{
    public static ActionResult<T> ToActionResult<T>(this ControllerBase controller, ApplicationResult<T> result)
    {
        if (result.IsSuccess)
        {
            return controller.Ok(result.Value);
        }

        var firstError = result.Errors[0];

        return firstError.Type switch
        {
            ApplicationErrorType.Unauthorized => controller.Unauthorized(new { message = firstError.Message }),
            ApplicationErrorType.Forbidden => controller.StatusCode(StatusCodes.Status403Forbidden, new { message = firstError.Message }),
            ApplicationErrorType.Conflict => controller.Conflict(new { message = firstError.Message }),
            ApplicationErrorType.NotFound => controller.NotFound(new { message = firstError.Message }),
            ApplicationErrorType.Validation => ToValidationProblem(controller, result.Errors),
            _ => controller.BadRequest(new { message = firstError.Message })
        };
    }

    private static ActionResult ToValidationProblem(ControllerBase controller, IReadOnlyList<ApplicationError> errors)
    {
        var validationErrors = errors
            .GroupBy(error => error.Field ?? string.Empty)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.Message).ToArray());

        return controller.BadRequest(new
        {
            message = "Validation failed.",
            errors = validationErrors
        });
    }
}

using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;

namespace FilmMaker.Application.Features.ProductionCompany.Projects.Common;

internal static class ProjectValidation
{
    public const int NameMaxLength = 200;

    public static ApplicationError? Name(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return new ApplicationError(ApplicationErrorType.Validation, "Project name is required.", "projectName");
        }

        if (name.Trim().Length > NameMaxLength)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation, $"Project name cannot exceed {NameMaxLength} characters.", "projectName");
        }

        return null;
    }

    public static ApplicationError? DateRange(DateOnly? startDate, DateOnly? endDate)
    {
        if (startDate is not null && endDate is not null && endDate < startDate)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation, "End date cannot be before start date.", "endDate");
        }

        return null;
    }

    public static ApplicationError? Status(string status)
    {
        if (!ProjectStatuses.IsKnown(status))
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                $"Status must be one of: {string.Join(", ", ProjectStatuses.All)}.",
                "status");
        }

        return null;
    }

    public static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}

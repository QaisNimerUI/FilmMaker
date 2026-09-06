using FilmMaker.Application.Common.Results;

namespace FilmMaker.Application.Features.Lookups.Common;

/// <summary>
/// Shared input validation for the lookup features (Countries, Cities, LocationTypes,
/// ServiceTypes, ProjectTypes, JobTitles). The limits mirror the database column sizes.
/// </summary>
internal static class LookupValidation
{
    public const int NameMaxLength = 100;
    public const int DescriptionMaxLength = 500;

    public static ApplicationError? Name(string? name, string lookupLabel)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return new ApplicationError(
                ApplicationErrorType.Validation, $"{lookupLabel} name is required.", "name");
        }

        if (name.Trim().Length > NameMaxLength)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                $"{lookupLabel} name cannot exceed {NameMaxLength} characters.",
                "name");
        }

        return null;
    }

    public static ApplicationError? Description(string? description)
    {
        if (!string.IsNullOrWhiteSpace(description) && description.Trim().Length > DescriptionMaxLength)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                $"Description cannot exceed {DescriptionMaxLength} characters.",
                "description");
        }

        return null;
    }

    public static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}

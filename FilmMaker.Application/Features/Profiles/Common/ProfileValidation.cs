using FilmMaker.Application.Common.Results;

namespace FilmMaker.Application.Features.Profiles.Common;

internal static class ProfileValidation
{
    public static ApplicationError? RequiredText(string? value, string fieldName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return new ApplicationError(ApplicationErrorType.Validation, $"{fieldName} is required.", fieldName);
        }

        if (value.Trim().Length > maxLength)
        {
            return new ApplicationError(ApplicationErrorType.Validation, $"{fieldName} cannot exceed {maxLength} characters.", fieldName);
        }

        return null;
    }

    public static ApplicationError? OptionalText(string? value, string fieldName, int? maxLength)
    {
        if (value is null || maxLength is null)
        {
            return null;
        }

        if (value.Trim().Length > maxLength.Value)
        {
            return new ApplicationError(ApplicationErrorType.Validation, $"{fieldName} cannot exceed {maxLength.Value} characters.", fieldName);
        }

        return null;
    }

    public static ApplicationError? RequiredId(long id, string fieldName)
    {
        if (id <= 0)
        {
            return new ApplicationError(ApplicationErrorType.Validation, $"{fieldName} must be a positive id.", fieldName);
        }

        return null;
    }

    public static ApplicationError? NonNegative(int? value, string fieldName)
    {
        if (value.HasValue && value.Value < 0)
        {
            return new ApplicationError(ApplicationErrorType.Validation, $"{fieldName} cannot be negative.", fieldName);
        }

        return null;
    }

    public static ApplicationError? NonNegative(decimal? value, string fieldName)
    {
        if (value.HasValue && value.Value < 0)
        {
            return new ApplicationError(ApplicationErrorType.Validation, $"{fieldName} cannot be negative.", fieldName);
        }

        return null;
    }

    public static ApplicationError? Percentage(decimal? value, string fieldName)
    {
        if (value.HasValue && (value.Value < 0 || value.Value > 100))
        {
            return new ApplicationError(ApplicationErrorType.Validation, $"{fieldName} must be between 0 and 100.", fieldName);
        }

        return null;
    }

    public static ApplicationError? CityIds(IReadOnlyList<long>? cityIds, string fieldName)
    {
        if (cityIds is null || cityIds.Count == 0)
        {
            return new ApplicationError(ApplicationErrorType.Validation, "At least one city is required.", fieldName);
        }

        if (cityIds.Any(cityId => cityId <= 0))
        {
            return new ApplicationError(ApplicationErrorType.Validation, "City ids must be positive.", fieldName);
        }

        return null;
    }

    public static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}

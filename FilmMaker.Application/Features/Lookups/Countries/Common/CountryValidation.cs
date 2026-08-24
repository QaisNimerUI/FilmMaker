using FilmMaker.Application.Common.Results;

namespace FilmMaker.Application.Features.Lookups.Countries.Common;

internal static class CountryValidation
{
    public static ApplicationError? Name(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return new ApplicationError(ApplicationErrorType.Validation, "Country name is required.", nameof(name));
        }

        if (name.Trim().Length > 100)
        {
            return new ApplicationError(ApplicationErrorType.Validation, "Country name cannot exceed 100 characters.", nameof(name));
        }

        return null;
    }
}

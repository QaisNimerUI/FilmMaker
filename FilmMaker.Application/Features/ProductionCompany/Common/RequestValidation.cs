using FilmMaker.Application.Common.Results;

namespace FilmMaker.Application.Features.ProductionCompany.Common;

/// <summary>
/// Shared validation for the production company's booking / visit / service requests.
/// </summary>
internal static class RequestValidation
{
    public static ApplicationError? NotInPast(DateOnly date, string field)
    {
        if (date < DateOnly.FromDateTime(DateTime.UtcNow))
        {
            return new ApplicationError(ApplicationErrorType.Validation, $"{field} cannot be in the past.", field);
        }

        return null;
    }

    public static ApplicationError? NotInPast(DateTime value, string field)
    {
        if (value.Date < DateTime.UtcNow.Date)
        {
            return new ApplicationError(ApplicationErrorType.Validation, $"{field} cannot be in the past.", field);
        }

        return null;
    }

    public static ApplicationError? DateRange(DateOnly startDate, DateOnly endDate)
    {
        if (endDate < startDate)
        {
            return new ApplicationError(ApplicationErrorType.Validation, "End date cannot be before start date.", "endDate");
        }

        return null;
    }

    public static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    /// <summary>
    /// Whether two optional date ranges should be treated as conflicting - either they actually
    /// overlap, or one side is missing a full range and overlap can't be ruled out. Used to decide
    /// whether a new service request duplicates an existing one at the same location.
    /// </summary>
    public static bool DateRangesConflict(
        DateOnly? existingStart, DateOnly? existingEnd, DateOnly? newStart, DateOnly? newEnd)
    {
        if (existingStart is null || existingEnd is null || newStart is null || newEnd is null)
        {
            return true;
        }

        return existingStart <= newEnd && newStart <= existingEnd;
    }
}

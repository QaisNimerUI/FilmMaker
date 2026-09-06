using FilmMaker.Application.Common.Results;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Common;

/// <summary>Shared validation for itineraries and their stops.</summary>
internal static class ItineraryValidation
{
    public static ApplicationError? Title(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return new ApplicationError(ApplicationErrorType.Validation, "Title is required.", "title");
        }

        if (value.Trim().Length > 200)
        {
            return new ApplicationError(ApplicationErrorType.Validation, "Title cannot exceed 200 characters.", "title");
        }

        return null;
    }

    public static ApplicationError? DateRange(DateOnly? startDate, DateOnly? endDate)
    {
        if (startDate is not null && endDate is not null && endDate < startDate)
        {
            return new ApplicationError(ApplicationErrorType.Validation, "End date cannot be before start date.", "endDate");
        }

        return null;
    }

    public static ApplicationError? TimeRange(TimeOnly? arrivalTime, TimeOnly? departureTime)
    {
        if (arrivalTime is not null && departureTime is not null && departureTime < arrivalTime)
        {
            return new ApplicationError(ApplicationErrorType.Validation, "Departure time cannot be before arrival time.", "departureTime");
        }

        return null;
    }

    /// <summary>A stop must point at exactly one place: an internal location OR an external name.</summary>
    public static ApplicationError? StopTarget(long? locationId, string? externalLocationName)
    {
        var hasLocation = locationId is not null;
        var hasExternal = !string.IsNullOrWhiteSpace(externalLocationName);

        if (hasLocation == hasExternal)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                "Provide either locationId or externalLocationName, but not both.",
                "locationId");
        }

        return null;
    }

    public static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    /// <summary>A required free-text field (crew / driver name, vehicle type, plate number, ...).</summary>
    public static ApplicationError? RequiredText(string? value, string field, int maxLength = 200)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return new ApplicationError(ApplicationErrorType.Validation, $"{field} is required.", field);
        }

        if (value.Trim().Length > maxLength)
        {
            return new ApplicationError(ApplicationErrorType.Validation, $"{field} cannot exceed {maxLength} characters.", field);
        }

        return null;
    }
}

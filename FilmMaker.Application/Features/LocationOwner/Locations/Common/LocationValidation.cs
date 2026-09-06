using FilmMaker.Application.Common.Results;

namespace FilmMaker.Application.Features.LocationOwner.Locations.Common;

internal static class LocationValidation
{
    public const int NameMaxLength = 200;
    public const int AddressMaxLength = 500;

    public static ApplicationError? Name(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return new ApplicationError(ApplicationErrorType.Validation, "Location name is required.", "name");
        }

        if (name.Trim().Length > NameMaxLength)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation, $"Location name cannot exceed {NameMaxLength} characters.", "name");
        }

        return null;
    }

    public static ApplicationError? Address(string? address)
    {
        if (!string.IsNullOrWhiteSpace(address) && address.Trim().Length > AddressMaxLength)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation, $"Address cannot exceed {AddressMaxLength} characters.", "address");
        }

        return null;
    }

    public static ApplicationError? Latitude(decimal? latitude)
    {
        if (latitude is < -90m or > 90m)
        {
            return new ApplicationError(ApplicationErrorType.Validation, "Latitude must be between -90 and 90.", "latitude");
        }

        return null;
    }

    public static ApplicationError? Longitude(decimal? longitude)
    {
        if (longitude is < -180m or > 180m)
        {
            return new ApplicationError(ApplicationErrorType.Validation, "Longitude must be between -180 and 180.", "longitude");
        }

        return null;
    }

    public static ApplicationError? Price(decimal? price, string field)
    {
        if (price is < 0m)
        {
            return new ApplicationError(ApplicationErrorType.Validation, $"{field} cannot be negative.", field);
        }

        return null;
    }

    public static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}

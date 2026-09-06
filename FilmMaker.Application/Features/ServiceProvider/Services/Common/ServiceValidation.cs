using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.Application.Common.Results;

namespace FilmMaker.Application.Features.ServiceProvider.Services.Common;

internal static class ServiceValidation
{
    public const int MaxImagesPerService = 20;
    public const long MaxImageBytes = 5 * 1024 * 1024;

    public static readonly string[] AllowedImageContentTypes = ["image/jpeg", "image/png", "image/webp"];

    public static ApplicationError? Name(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return new ApplicationError(ApplicationErrorType.Validation, "Name is required.", "name");
        }

        if (value.Trim().Length > 200)
        {
            return new ApplicationError(ApplicationErrorType.Validation, "Name cannot exceed 200 characters.", "name");
        }

        return null;
    }

    public static ApplicationError? StartingPrice(decimal? value)
    {
        if (value is < 0)
        {
            return new ApplicationError(ApplicationErrorType.Validation, "Starting price cannot be negative.", "startingPrice");
        }

        return null;
    }

    public static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public static ApplicationError? ImageFile(AssetFile file)
    {
        if (file.Length <= 0)
        {
            return new ApplicationError(ApplicationErrorType.Validation, "An image file cannot be empty.", "file");
        }

        if (!AllowedImageContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
        {
            return new ApplicationError(ApplicationErrorType.Validation, "Image must be a JPG, PNG or WebP file.", "file");
        }

        if (file.Length > MaxImageBytes)
        {
            return new ApplicationError(ApplicationErrorType.Validation, "Each image cannot exceed 5 MB.", "file");
        }

        return null;
    }
}

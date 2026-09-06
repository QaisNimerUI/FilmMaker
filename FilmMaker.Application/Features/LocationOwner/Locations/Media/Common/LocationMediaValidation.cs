using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;

namespace FilmMaker.Application.Features.LocationOwner.Locations.Media.Common;

internal static class LocationMediaValidation
{
    public const int MaxMediaPerLocation = 30;
    public const long MaxImageBytes = 5 * 1024 * 1024;
    public const long MaxVideoBytes = 100 * 1024 * 1024;

    public static readonly string[] AllowedImageContentTypes = ["image/jpeg", "image/png", "image/webp"];
    public static readonly string[] AllowedVideoContentTypes = ["video/mp4", "video/quicktime", "video/webm"];

    /// <summary>
    /// Validates an uploaded media file. On success the value is the resolved
    /// <see cref="LocationMediaTypes"/> string ("Image" or "Video").
    /// </summary>
    public static ApplicationResult<string> Validate(AssetFile file)
    {
        if (file.Length <= 0)
        {
            return Fail("A media file cannot be empty.");
        }

        var isImage = AllowedImageContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase);
        var isVideo = AllowedVideoContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase);

        if (!isImage && !isVideo)
        {
            return Fail("Media must be a JPG, PNG or WebP image, or an MP4, MOV or WebM video.");
        }

        if (isImage && file.Length > MaxImageBytes)
        {
            return Fail("Each image cannot exceed 5 MB.");
        }

        if (isVideo && file.Length > MaxVideoBytes)
        {
            return Fail("Each video cannot exceed 100 MB.");
        }

        return ApplicationResult<string>.Success(isImage ? LocationMediaTypes.Image : LocationMediaTypes.Video);
    }

    private static ApplicationResult<string> Fail(string message)
    {
        return ApplicationResult<string>.Failure(
            new ApplicationError(ApplicationErrorType.Validation, message, "file"));
    }
}

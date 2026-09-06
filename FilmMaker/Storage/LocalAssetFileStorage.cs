using FilmMaker.Application.Abstractions.Storage;

namespace FilmMaker.API.Storage;

public sealed class LocalAssetFileStorage : IAssetFileStorage
{
    private static readonly Dictionary<string, string> ExtensionByContentType = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/jpeg"] = ".jpg",
        ["image/png"] = ".png",
        ["image/webp"] = ".webp",
        ["video/mp4"] = ".mp4",
        ["video/quicktime"] = ".mov",
        ["video/webm"] = ".webm"
    };

    private readonly IWebHostEnvironment _environment;

    public LocalAssetFileStorage(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> SaveProductionCompanyLogoAsync(
        AssetFile file,
        CancellationToken cancellationToken)
    {
        return await SaveAsync(file, Path.Combine("assets", "production-companies", "logos"), cancellationToken);
    }

    public async Task<string> SaveServiceProviderProfileImageAsync(
        AssetFile file,
        CancellationToken cancellationToken)
    {
        return await SaveAsync(file, Path.Combine("assets", "service-providers", "profile-images"), cancellationToken);
    }

    public async Task<string> SaveVerificationIdentityDocumentAsync(
        AssetFile file,
        CancellationToken cancellationToken)
    {
        return await SaveAsync(file, Path.Combine("assets", "verification-requests", "identity-documents"), cancellationToken);
    }

    public async Task<string> SaveVerificationIbanDocumentAsync(
        AssetFile file,
        CancellationToken cancellationToken)
    {
        return await SaveAsync(file, Path.Combine("assets", "verification-requests", "iban-documents"), cancellationToken);
    }

    public async Task<string> SaveLocationMediaAsync(
        AssetFile file,
        CancellationToken cancellationToken)
    {
        return await SaveAsync(file, Path.Combine("assets", "locations", "media"), cancellationToken);
    }

    public async Task<string> SaveServiceImageAsync(
        AssetFile file,
        CancellationToken cancellationToken)
    {
        return await SaveAsync(file, Path.Combine("assets", "services", "images"), cancellationToken);
    }

    private async Task<string> SaveAsync(
        AssetFile file,
        string relativeDirectory,
        CancellationToken cancellationToken)
    {
        if (!ExtensionByContentType.TryGetValue(file.ContentType, out var extension))
        {
            extension = Path.GetExtension(file.FileName);
        }

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var webRootPath = _environment.WebRootPath
            ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        var targetDirectory = Path.Combine(webRootPath, relativeDirectory);

        Directory.CreateDirectory(targetDirectory);

        var targetPath = Path.Combine(targetDirectory, fileName);
        await using var output = File.Create(targetPath);
        await file.Content.CopyToAsync(output, cancellationToken);

        return "/" + Path.Combine(relativeDirectory, fileName).Replace('\\', '/');
    }
}

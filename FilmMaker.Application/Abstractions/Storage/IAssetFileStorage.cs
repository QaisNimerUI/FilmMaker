namespace FilmMaker.Application.Abstractions.Storage;

public sealed record AssetFile(
    Stream Content,
    string FileName,
    string ContentType,
    long Length);

public interface IAssetFileStorage
{
    Task<string> SaveProductionCompanyLogoAsync(
        AssetFile file,
        CancellationToken cancellationToken);

    Task<string> SaveServiceProviderProfileImageAsync(
        AssetFile file,
        CancellationToken cancellationToken);

    Task<string> SaveVerificationIdentityDocumentAsync(
        AssetFile file,
        CancellationToken cancellationToken);

    Task<string> SaveVerificationIbanDocumentAsync(
        AssetFile file,
        CancellationToken cancellationToken);

    Task<string> SaveLocationMediaAsync(
        AssetFile file,
        CancellationToken cancellationToken);

    Task<string> SaveServiceImageAsync(
        AssetFile file,
        CancellationToken cancellationToken);
}

using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ServiceProvider.Common;
using FilmMaker.Application.Features.ServiceProvider.Services.Common;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.ServiceProvider.Services.Images.Add;

public sealed record AddServiceImageRequest(
    AssetFile File,
    bool? IsPrimary,
    int? DisplayOrder);

/// <summary>Adds an image to a service the current provider owns. The first image becomes primary.</summary>
public sealed class AddServiceImageUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAssetFileStorage _assetFileStorage;

    public AddServiceImageUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService,
        IAssetFileStorage assetFileStorage)
    {
        _context = context;
        _currentUserService = currentUserService;
        _assetFileStorage = assetFileStorage;
    }

    public async Task<ApplicationResult<ServiceImageResponse>> ExecuteAsync(
        long serviceId,
        AddServiceImageRequest request,
        CancellationToken cancellationToken)
    {
        var providerResult = await CurrentServiceProviderGuard.EnsureCurrentUserIsActiveServiceProviderAsync(
            _context, _currentUserService, cancellationToken);

        if (!providerResult.IsSuccess)
        {
            return ApplicationResult<ServiceImageResponse>.Failure(providerResult.Errors.ToArray());
        }

        var validationError = ServiceValidation.ImageFile(request.File);
        if (validationError is not null)
        {
            return ApplicationResult<ServiceImageResponse>.Failure(validationError);
        }

        var serviceResult = await OwnedService.LoadAsync(
            _context, serviceId, providerResult.Value!.Id, cancellationToken, includeImages: true);

        if (!serviceResult.IsSuccess)
        {
            return ApplicationResult<ServiceImageResponse>.Failure(serviceResult.Errors.ToArray());
        }

        var service = serviceResult.Value!;

        if (!service.IsActive)
        {
            return ApplicationResult<ServiceImageResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "A deactivated service cannot receive images. Reactivate it first."));
        }

        var activeImages = service.ServiceImages.Where(image => image.IsActive).ToList();

        if (activeImages.Count >= ServiceValidation.MaxImagesPerService)
        {
            return ApplicationResult<ServiceImageResponse>.Failure(new ApplicationError(
                ApplicationErrorType.Conflict,
                $"A service cannot have more than {ServiceValidation.MaxImagesPerService} images."));
        }

        var currentUserId = _currentUserService.UserId;
        var now = DateTime.UtcNow;
        var imageUrl = await _assetFileStorage.SaveServiceImageAsync(request.File, cancellationToken);

        var makePrimary = request.IsPrimary == true || activeImages.Count == 0;

        if (makePrimary)
        {
            foreach (var sibling in activeImages.Where(image => image.IsPrimary))
            {
                sibling.IsPrimary = false;
                sibling.UpdatedAt = now;
                sibling.UpdatedBy = currentUserId;
            }
        }

        var displayOrder = request.DisplayOrder
            ?? (activeImages.Count == 0 ? 0 : activeImages.Max(image => image.DisplayOrder) + 1);

        var image = new ServiceImage
        {
            ServiceId = service.Id,
            ImageUrl = imageUrl,
            DisplayOrder = displayOrder,
            IsPrimary = makePrimary,
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.ServiceImages.Add(image);
        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ServiceImageResponse>.Success(ServiceProjections.ToImageResponse(image));
    }
}

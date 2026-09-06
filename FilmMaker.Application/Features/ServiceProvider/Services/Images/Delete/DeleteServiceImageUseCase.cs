using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ServiceProvider.Common;
using FilmMaker.Application.Features.ServiceProvider.Services.Common;

namespace FilmMaker.Application.Features.ServiceProvider.Services.Images.Delete;

/// <summary>
/// Soft delete of one service image. If it was the primary, the next remaining image (by display
/// order) is promoted so the service still has a primary when any images remain.
/// </summary>
public sealed class DeleteServiceImageUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteServiceImageUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ServiceStateResponse>> ExecuteAsync(
        long serviceId,
        long imageId,
        CancellationToken cancellationToken)
    {
        var providerResult = await CurrentServiceProviderGuard.EnsureCurrentUserIsActiveServiceProviderAsync(
            _context, _currentUserService, cancellationToken);

        if (!providerResult.IsSuccess)
        {
            return ApplicationResult<ServiceStateResponse>.Failure(providerResult.Errors.ToArray());
        }

        var serviceResult = await OwnedService.LoadAsync(
            _context, serviceId, providerResult.Value!.Id, cancellationToken, includeImages: true);

        if (!serviceResult.IsSuccess)
        {
            return ApplicationResult<ServiceStateResponse>.Failure(serviceResult.Errors.ToArray());
        }

        var service = serviceResult.Value!;
        var image = service.ServiceImages.FirstOrDefault(image => image.Id == imageId);

        if (image is null)
        {
            return ApplicationResult<ServiceStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Service image was not found."));
        }

        if (!image.IsActive)
        {
            return ApplicationResult<ServiceStateResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Service image is already deleted."));
        }

        var currentUserId = _currentUserService.UserId;
        var now = DateTime.UtcNow;
        var wasPrimary = image.IsPrimary;

        image.IsActive = false;
        image.IsPrimary = false;
        image.UpdatedAt = now;
        image.UpdatedBy = currentUserId;

        if (wasPrimary)
        {
            var nextPrimary = service.ServiceImages
                .Where(other => other.IsActive && other.Id != imageId)
                .OrderBy(other => other.DisplayOrder)
                .FirstOrDefault();

            if (nextPrimary is not null)
            {
                nextPrimary.IsPrimary = true;
                nextPrimary.UpdatedAt = now;
                nextPrimary.UpdatedBy = currentUserId;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ServiceStateResponse>.Success(
            new ServiceStateResponse("Service image deleted successfully.", image.Id, image.IsActive));
    }
}

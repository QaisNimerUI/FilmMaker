using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ServiceProvider.Common;
using FilmMaker.Application.Features.ServiceProvider.Services.Common;

namespace FilmMaker.Application.Features.ServiceProvider.Services.Images.SetPrimary;

/// <summary>Makes one image the service's primary image; the previous primary is cleared.</summary>
public sealed class SetPrimaryServiceImageUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public SetPrimaryServiceImageUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ServiceImageResponse>> ExecuteAsync(
        long serviceId,
        long imageId,
        CancellationToken cancellationToken)
    {
        var providerResult = await CurrentServiceProviderGuard.EnsureCurrentUserIsActiveServiceProviderAsync(
            _context, _currentUserService, cancellationToken);

        if (!providerResult.IsSuccess)
        {
            return ApplicationResult<ServiceImageResponse>.Failure(providerResult.Errors.ToArray());
        }

        var serviceResult = await OwnedService.LoadAsync(
            _context, serviceId, providerResult.Value!.Id, cancellationToken, includeImages: true);

        if (!serviceResult.IsSuccess)
        {
            return ApplicationResult<ServiceImageResponse>.Failure(serviceResult.Errors.ToArray());
        }

        var service = serviceResult.Value!;
        var image = service.ServiceImages.FirstOrDefault(image => image.Id == imageId && image.IsActive);

        if (image is null)
        {
            return ApplicationResult<ServiceImageResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Service image was not found."));
        }

        var currentUserId = _currentUserService.UserId;
        var now = DateTime.UtcNow;

        foreach (var sibling in service.ServiceImages.Where(other => other.IsActive && other.IsPrimary && other.Id != imageId))
        {
            sibling.IsPrimary = false;
            sibling.UpdatedAt = now;
            sibling.UpdatedBy = currentUserId;
        }

        if (!image.IsPrimary)
        {
            image.IsPrimary = true;
            image.UpdatedAt = now;
            image.UpdatedBy = currentUserId;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ServiceImageResponse>.Success(ServiceProjections.ToImageResponse(image));
    }
}

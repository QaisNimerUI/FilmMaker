using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ServiceProvider.Common;
using FilmMaker.Application.Features.ServiceProvider.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProvider.Services.Images.GetForService;

/// <summary>Every active image on a service the current provider owns, ordered by display order.</summary>
public sealed class GetServiceImagesUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetServiceImagesUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<ServiceImageResponse>>> ExecuteAsync(
        long serviceId,
        CancellationToken cancellationToken)
    {
        var providerResult = await CurrentServiceProviderGuard.EnsureCurrentUserIsActiveServiceProviderAsync(
            _context, _currentUserService, cancellationToken);

        if (!providerResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<ServiceImageResponse>>.Failure(providerResult.Errors.ToArray());
        }

        var serviceResult = await OwnedService.LoadAsync(
            _context, serviceId, providerResult.Value!.Id, cancellationToken);

        if (!serviceResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<ServiceImageResponse>>.Failure(serviceResult.Errors.ToArray());
        }

        var images = await _context.ServiceImages
            .AsNoTracking()
            .Where(image => image.ServiceId == serviceId && image.IsActive)
            .OrderBy(image => image.DisplayOrder)
            .Select(image => new ServiceImageResponse(
                image.Id,
                image.ServiceId,
                image.ImageUrl,
                image.DisplayOrder,
                image.IsPrimary,
                image.CreatedAt,
                image.UpdatedAt))
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<ServiceImageResponse>>.Success(images);
    }
}

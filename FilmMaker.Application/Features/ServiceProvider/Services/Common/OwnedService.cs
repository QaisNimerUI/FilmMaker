using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProvider.Services.Common;

internal static class OwnedService
{
    /// <summary>
    /// Loads a tracked <see cref="Service"/> by id and confirms it belongs to
    /// <paramref name="serviceProviderId"/>. A missing service and one owned by another provider
    /// both return the same <c>NotFound</c>. The <c>IsActive</c> state is not filtered - the caller
    /// decides whether a deactivated service is acceptable. Pass <paramref name="includeImages"/> to
    /// eager-load <see cref="Service.ServiceImages"/>.
    /// </summary>
    public static async Task<ApplicationResult<Service>> LoadAsync(
        IFilmMakerDbContext context,
        long serviceId,
        long serviceProviderId,
        CancellationToken cancellationToken,
        bool includeImages = false)
    {
        var query = context.Services.AsQueryable();

        if (includeImages)
        {
            query = query.Include(service => service.ServiceImages);
        }

        var service = await query.FirstOrDefaultAsync(service => service.Id == serviceId, cancellationToken);

        if (service is null || service.ServiceProviderId != serviceProviderId)
        {
            return ApplicationResult<Service>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Service was not found."));
        }

        return ApplicationResult<Service>.Success(service);
    }
}

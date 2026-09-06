using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.ServiceTypes.Deactivate;

public sealed class DeactivateServiceTypeUseCase
{
    private readonly IFilmMakerDbContext _context;

    public DeactivateServiceTypeUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<LookupDeactivatedResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var serviceType = await _context.ServiceTypes
            .FirstOrDefaultAsync(serviceType => serviceType.Id == id && serviceType.IsActive, cancellationToken);

        if (serviceType is null)
        {
            return ApplicationResult<LookupDeactivatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Service type was not found or is already inactive."));
        }

        var isInUse = await _context.Services.AnyAsync(service => service.ServiceTypeId == id && service.IsActive, cancellationToken)
            || await _context.ServiceProviderProfiles.AnyAsync(provider => provider.ServiceTypeId == id && provider.IsActive, cancellationToken)
            || await _context.ServiceRequests.AnyAsync(request => request.ServiceTypeId == id && request.IsActive, cancellationToken);

        if (isInUse)
        {
            return ApplicationResult<LookupDeactivatedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "This service type is in use and cannot be deactivated."));
        }

        serviceType.IsActive = false;
        serviceType.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<LookupDeactivatedResponse>.Success(
            new LookupDeactivatedResponse("Service type deactivated successfully.", serviceType.Id, serviceType.IsActive));
    }
}

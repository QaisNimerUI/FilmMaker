using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ServiceProvider.Common;
using FilmMaker.Application.Features.ServiceProvider.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProvider.Services.Update;

/// <summary>
/// Partial update: only the fields present in the request are changed. A field left out (or sent
/// as <c>null</c>) keeps its current value.
/// </summary>
public sealed record UpdateServiceRequest(
    string? Name,
    long? ServiceTypeId,
    string? Description,
    decimal? StartingPrice);

public sealed class UpdateServiceUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateServiceUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ServiceResponse>> ExecuteAsync(
        long id,
        UpdateServiceRequest request,
        CancellationToken cancellationToken)
    {
        var providerResult = await CurrentServiceProviderGuard.EnsureCurrentUserIsActiveServiceProviderAsync(
            _context, _currentUserService, cancellationToken);

        if (!providerResult.IsSuccess)
        {
            return ApplicationResult<ServiceResponse>.Failure(providerResult.Errors.ToArray());
        }

        var serviceResult = await OwnedService.LoadAsync(
            _context, id, providerResult.Value!.Id, cancellationToken);

        if (!serviceResult.IsSuccess)
        {
            return ApplicationResult<ServiceResponse>.Failure(serviceResult.Errors.ToArray());
        }

        var service = serviceResult.Value!;

        if (!service.IsActive)
        {
            return ApplicationResult<ServiceResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "A deactivated service cannot be edited. Reactivate it first."));
        }

        var validationError = (request.Name is null ? null : ServiceValidation.Name(request.Name))
            ?? ServiceValidation.StartingPrice(request.StartingPrice);

        if (validationError is not null)
        {
            return ApplicationResult<ServiceResponse>.Failure(validationError);
        }

        if (request.ServiceTypeId is not null)
        {
            var serviceTypeExists = await _context.ServiceTypes
                .AnyAsync(serviceType => serviceType.Id == request.ServiceTypeId && serviceType.IsActive, cancellationToken);

            if (!serviceTypeExists)
            {
                return ApplicationResult<ServiceResponse>.Failure(
                    new ApplicationError(ApplicationErrorType.Validation, "Service type was not found or is inactive.", "serviceTypeId"));
            }

            service.ServiceTypeId = request.ServiceTypeId.Value;
        }

        if (request.Name is not null)
        {
            service.Name = request.Name.Trim();
        }

        if (request.Description is not null)
        {
            service.Description = ServiceValidation.NormalizeOptionalText(request.Description);
        }

        if (request.StartingPrice is not null)
        {
            service.StartingPrice = request.StartingPrice;
        }

        service.UpdatedAt = DateTime.UtcNow;
        service.UpdatedBy = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.Services
            .AsNoTracking()
            .Where(saved => saved.Id == service.Id)
            .Select(ServiceProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ServiceResponse>.Success(response);
    }
}

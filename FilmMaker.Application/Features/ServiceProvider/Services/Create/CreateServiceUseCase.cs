using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ServiceProvider.Common;
using FilmMaker.Application.Features.ServiceProvider.Services.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProvider.Services.Create;

public sealed record CreateServiceRequest(
    string Name,
    long ServiceTypeId,
    string? Description,
    decimal? StartingPrice);

/// <summary>A service provider adds a service to their catalog.</summary>
public sealed class CreateServiceUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateServiceUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ServiceResponse>> ExecuteAsync(
        CreateServiceRequest request,
        CancellationToken cancellationToken)
    {
        var providerResult = await CurrentServiceProviderGuard.EnsureCurrentUserIsActiveServiceProviderAsync(
            _context, _currentUserService, cancellationToken);

        if (!providerResult.IsSuccess)
        {
            return ApplicationResult<ServiceResponse>.Failure(providerResult.Errors.ToArray());
        }

        var validationError = ServiceValidation.Name(request.Name)
            ?? ServiceValidation.StartingPrice(request.StartingPrice);

        if (validationError is not null)
        {
            return ApplicationResult<ServiceResponse>.Failure(validationError);
        }

        var serviceTypeExists = await _context.ServiceTypes
            .AnyAsync(serviceType => serviceType.Id == request.ServiceTypeId && serviceType.IsActive, cancellationToken);

        if (!serviceTypeExists)
        {
            return ApplicationResult<ServiceResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Validation, "Service type was not found or is inactive.", "serviceTypeId"));
        }

        var currentUserId = _currentUserService.UserId;

        var service = new Service
        {
            ServiceProviderId = providerResult.Value!.Id,
            ServiceTypeId = request.ServiceTypeId,
            Name = request.Name.Trim(),
            Description = ServiceValidation.NormalizeOptionalText(request.Description),
            StartingPrice = request.StartingPrice,
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.Services.Add(service);
        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.Services
            .AsNoTracking()
            .Where(saved => saved.Id == service.Id)
            .Select(ServiceProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ServiceResponse>.Success(response);
    }
}

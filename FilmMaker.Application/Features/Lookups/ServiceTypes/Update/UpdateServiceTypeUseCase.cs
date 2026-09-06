using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using FilmMaker.Application.Features.Lookups.ServiceTypes.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.ServiceTypes.Update;

/// <summary>
/// Partial update: only the fields present in the request are changed. A field left out (or sent
/// as <c>null</c>) keeps its current value. Send <c>Description</c> as an empty string to clear it.
/// </summary>
public sealed record UpdateServiceTypeRequest(string? Name, string? Description);

public sealed class UpdateServiceTypeUseCase
{
    private readonly IFilmMakerDbContext _context;

    public UpdateServiceTypeUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<ServiceTypeResponse>> ExecuteAsync(
        long id,
        UpdateServiceTypeRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = (request.Name is null ? null : LookupValidation.Name(request.Name, "Service type"))
            ?? LookupValidation.Description(request.Description);

        if (validationError is not null)
        {
            return ApplicationResult<ServiceTypeResponse>.Failure(validationError);
        }

        var serviceType = await _context.ServiceTypes
            .FirstOrDefaultAsync(serviceType => serviceType.Id == id && serviceType.IsActive, cancellationToken);

        if (serviceType is null)
        {
            return ApplicationResult<ServiceTypeResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Service type was not found or is inactive."));
        }

        if (request.Name is not null)
        {
            var name = request.Name.Trim();

            var nameTaken = await _context.ServiceTypes
                .AnyAsync(
                    other => other.Id != id && other.IsActive && other.Name == name,
                    cancellationToken);

            if (nameTaken)
            {
                return ApplicationResult<ServiceTypeResponse>.Failure(
                    new ApplicationError(ApplicationErrorType.Conflict, "A service type with this name already exists.", "name"));
            }

            serviceType.Name = name;
        }

        if (request.Description is not null)
        {
            serviceType.Description = LookupValidation.NormalizeDescription(request.Description);
        }

        serviceType.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ServiceTypeResponse>.Success(new ServiceTypeResponse(
            serviceType.Id,
            serviceType.Name,
            serviceType.Description,
            serviceType.IsActive,
            serviceType.CreatedAt,
            serviceType.UpdatedAt));
    }
}

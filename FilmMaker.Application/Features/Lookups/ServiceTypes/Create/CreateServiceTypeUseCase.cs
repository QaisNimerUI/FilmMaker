using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Lookups.Common;
using FilmMaker.Application.Features.Lookups.ServiceTypes.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.ServiceTypes.Create;

public sealed record CreateServiceTypeRequest(string Name, string? Description);

public sealed class CreateServiceTypeUseCase
{
    private readonly IFilmMakerDbContext _context;

    public CreateServiceTypeUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResult<ServiceTypeResponse>> ExecuteAsync(
        CreateServiceTypeRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = LookupValidation.Name(request.Name, "Service type")
            ?? LookupValidation.Description(request.Description);

        if (validationError is not null)
        {
            return ApplicationResult<ServiceTypeResponse>.Failure(validationError);
        }

        var name = request.Name.Trim();

        // Name comparison is case-insensitive at the database level (default SQL Server collation).
        var nameTaken = await _context.ServiceTypes
            .AnyAsync(serviceType => serviceType.IsActive && serviceType.Name == name, cancellationToken);

        if (nameTaken)
        {
            return ApplicationResult<ServiceTypeResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "A service type with this name already exists.", "name"));
        }

        var serviceType = new ServiceType
        {
            Name = name,
            Description = LookupValidation.NormalizeDescription(request.Description),
            IsActive = true
        };

        _context.ServiceTypes.Add(serviceType);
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

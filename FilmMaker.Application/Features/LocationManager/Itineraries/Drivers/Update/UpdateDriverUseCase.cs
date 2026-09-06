using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Drivers.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Drivers.Update;

/// <summary>Partial update: only fields present in the request change.</summary>
public sealed record UpdateDriverRequest(
    string? FullName,
    string? PhoneNumber,
    string? LicenseNumber,
    string? Notes);

public sealed class UpdateDriverUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateDriverUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<DriverResponse>> ExecuteAsync(
        long itineraryId,
        long driverId,
        UpdateDriverRequest request,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<DriverResponse>.Failure(managerResult.Errors.ToArray());
        }

        var itineraryResult = await OwnedItinerary.LoadActiveTrackedAsync(
            _context, itineraryId, managerResult.Value!.Id, cancellationToken);

        if (!itineraryResult.IsSuccess)
        {
            return ApplicationResult<DriverResponse>.Failure(itineraryResult.Errors.ToArray());
        }

        var driver = await _context.ItineraryDrivers
            .FirstOrDefaultAsync(
                driver => driver.Id == driverId && driver.ItineraryId == itineraryId && driver.IsActive,
                cancellationToken);

        if (driver is null)
        {
            return ApplicationResult<DriverResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Driver was not found."));
        }

        if (request.FullName is not null)
        {
            var nameError = ItineraryValidation.RequiredText(request.FullName, "fullName");
            if (nameError is not null)
            {
                return ApplicationResult<DriverResponse>.Failure(nameError);
            }

            driver.FullName = request.FullName.Trim();
        }

        if (request.PhoneNumber is not null)
        {
            driver.PhoneNumber = ItineraryValidation.NormalizeOptionalText(request.PhoneNumber);
        }

        if (request.LicenseNumber is not null)
        {
            driver.LicenseNumber = ItineraryValidation.NormalizeOptionalText(request.LicenseNumber);
        }

        if (request.Notes is not null)
        {
            driver.Notes = ItineraryValidation.NormalizeOptionalText(request.Notes);
        }

        driver.UpdatedAt = DateTime.UtcNow;
        driver.UpdatedBy = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.ItineraryDrivers
            .AsNoTracking()
            .Where(saved => saved.Id == driver.Id)
            .Select(DriverProjections.ToResponse)
            .FirstAsync(cancellationToken);

        return ApplicationResult<DriverResponse>.Success(response);
    }
}

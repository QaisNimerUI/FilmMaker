using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Drivers.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Drivers.Add;

public sealed record AddDriverRequest(
    string FullName,
    string? PhoneNumber,
    string? LicenseNumber,
    string? Notes);

/// <summary>Adds a driver to an itinerary the current manager owns.</summary>
public sealed class AddDriverUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public AddDriverUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<DriverResponse>> ExecuteAsync(
        long itineraryId,
        AddDriverRequest request,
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

        var validationError = ItineraryValidation.RequiredText(request.FullName, "fullName");
        if (validationError is not null)
        {
            return ApplicationResult<DriverResponse>.Failure(validationError);
        }

        var currentUserId = _currentUserService.UserId;

        var driver = new ItineraryDriver
        {
            ItineraryId = itineraryId,
            FullName = request.FullName.Trim(),
            PhoneNumber = ItineraryValidation.NormalizeOptionalText(request.PhoneNumber),
            LicenseNumber = ItineraryValidation.NormalizeOptionalText(request.LicenseNumber),
            Notes = ItineraryValidation.NormalizeOptionalText(request.Notes),
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.ItineraryDrivers.Add(driver);
        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.ItineraryDrivers
            .AsNoTracking()
            .Where(saved => saved.Id == driver.Id)
            .Select(DriverProjections.ToResponse)
            .FirstAsync(cancellationToken);

        return ApplicationResult<DriverResponse>.Success(response);
    }
}

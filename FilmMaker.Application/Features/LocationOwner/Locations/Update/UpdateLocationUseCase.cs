using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.Locations.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.Locations.Update;

/// <summary>
/// Partial update: only the fields present in the request are changed. A field left out (or sent
/// as <c>null</c>) keeps its current value. Media is managed through the media endpoints, not here.
/// </summary>
public sealed record UpdateLocationRequest(
    long? LocationTypeId,
    long? CityId,
    string? Name,
    string? Description,
    string? Address,
    decimal? Latitude,
    decimal? Longitude,
    decimal? DailyPrice,
    decimal? HourlyPrice,
    bool? IsThisLocationPublic);

public sealed class UpdateLocationUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateLocationUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<LocationResponse>> ExecuteAsync(
        long id,
        UpdateLocationRequest request,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<LocationResponse>.Failure(ownerResult.Errors.ToArray());
        }

        var validationError = Validate(request);
        if (validationError is not null)
        {
            return ApplicationResult<LocationResponse>.Failure(validationError);
        }

        var locationResult = await OwnedLocation.LoadAsync(_context, id, ownerResult.Value!.Id, cancellationToken);
        if (!locationResult.IsSuccess)
        {
            return ApplicationResult<LocationResponse>.Failure(locationResult.Errors.ToArray());
        }

        var location = locationResult.Value!;

        if (!location.IsActive)
        {
            return ApplicationResult<LocationResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "An archived location cannot be edited. Restore it first."));
        }

        if (request.LocationTypeId is not null)
        {
            var active = await _context.LocationTypes
                .AnyAsync(locationType => locationType.Id == request.LocationTypeId && locationType.IsActive, cancellationToken);

            if (!active)
            {
                return ApplicationResult<LocationResponse>.Failure(
                    new ApplicationError(ApplicationErrorType.Validation, "Location type was not found or is inactive.", "locationTypeId"));
            }

            location.LocationTypeId = request.LocationTypeId.Value;
        }

        if (request.CityId is not null)
        {
            var active = await _context.Cities
                .AnyAsync(city => city.Id == request.CityId && city.IsActive, cancellationToken);

            if (!active)
            {
                return ApplicationResult<LocationResponse>.Failure(
                    new ApplicationError(ApplicationErrorType.Validation, "City was not found or is inactive.", "cityId"));
            }

            location.CityId = request.CityId.Value;
        }

        if (request.Name is not null)
        {
            location.Name = request.Name.Trim();
        }

        if (request.Description is not null)
        {
            location.Description = LocationValidation.NormalizeOptionalText(request.Description);
        }

        if (request.Address is not null)
        {
            location.Address = LocationValidation.NormalizeOptionalText(request.Address);
        }

        if (request.Latitude is not null)
        {
            location.Latitude = request.Latitude;
        }

        if (request.Longitude is not null)
        {
            location.Longitude = request.Longitude;
        }

        if (request.DailyPrice is not null)
        {
            location.DailyPrice = request.DailyPrice;
        }

        if (request.HourlyPrice is not null)
        {
            location.HourlyPrice = request.HourlyPrice;
        }

        if (request.IsThisLocationPublic is not null)
        {
            location.IsThisLocationPublic = request.IsThisLocationPublic.Value;
        }

        location.UpdatedAt = DateTime.UtcNow;
        location.UpdatedBy = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.Locations
            .AsNoTracking()
            .Where(saved => saved.Id == location.Id)
            .Select(LocationProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<LocationResponse>.Success(response);
    }

    private static ApplicationError? Validate(UpdateLocationRequest request)
    {
        return (request.Name is null ? null : LocationValidation.Name(request.Name))
            ?? LocationValidation.Address(request.Address)
            ?? LocationValidation.Latitude(request.Latitude)
            ?? LocationValidation.Longitude(request.Longitude)
            ?? LocationValidation.Price(request.DailyPrice, "dailyPrice")
            ?? LocationValidation.Price(request.HourlyPrice, "hourlyPrice");
    }
}

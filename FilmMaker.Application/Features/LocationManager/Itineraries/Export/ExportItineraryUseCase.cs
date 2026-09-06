using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Documents;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Export;

/// <summary>
/// Gathers an itinerary and its crew / drivers / vehicles / stops into an
/// <see cref="ItineraryExportModel"/> and renders it to a PDF. Only the owning manager may export,
/// and only an active itinerary.
/// </summary>
public sealed class ExportItineraryUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IItineraryPdfGenerator _pdfGenerator;

    public ExportItineraryUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService,
        IItineraryPdfGenerator pdfGenerator)
    {
        _context = context;
        _currentUserService = currentUserService;
        _pdfGenerator = pdfGenerator;
    }

    public async Task<ApplicationResult<ItineraryExportFile>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<ItineraryExportFile>.Failure(managerResult.Errors.ToArray());
        }

        var managerId = managerResult.Value!.Id;

        var header = await _context.Itineraries
            .AsNoTracking()
            .Where(itinerary => itinerary.Id == id
                && itinerary.LocationManagerId == managerId
                && itinerary.IsActive)
            .Select(itinerary => new
            {
                itinerary.Id,
                itinerary.Title,
                ProjectName = itinerary.Project == null ? null : itinerary.Project.ProjectName,
                itinerary.StartDate,
                itinerary.EndDate
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (header is null)
        {
            return ApplicationResult<ItineraryExportFile>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Itinerary was not found."));
        }

        var stops = await _context.ItineraryStops
            .AsNoTracking()
            .Where(stop => stop.ItineraryId == id && stop.IsActive)
            .OrderBy(stop => stop.StopOrder)
            .Select(stop => new ItineraryExportStop(
                stop.StopOrder,
                stop.ExternalLocationName ?? (stop.Location == null ? null : stop.Location.Name),
                stop.Latitude ?? (stop.Location == null ? null : stop.Location.Latitude),
                stop.Longitude ?? (stop.Location == null ? null : stop.Location.Longitude),
                stop.VisitDate,
                stop.ArrivalTime,
                stop.DepartureTime,
                stop.Notes))
            .ToListAsync(cancellationToken);

        var crewMembers = await _context.ItineraryCrewMembers
            .AsNoTracking()
            .Where(crewMember => crewMember.ItineraryId == id && crewMember.IsActive)
            .OrderBy(crewMember => crewMember.Id)
            .Select(crewMember => new ItineraryExportCrewMember(
                crewMember.FullName,
                crewMember.JobTitle.Name,
                crewMember.PhoneNumber,
                crewMember.Notes))
            .ToListAsync(cancellationToken);

        var drivers = await _context.ItineraryDrivers
            .AsNoTracking()
            .Where(driver => driver.ItineraryId == id && driver.IsActive)
            .OrderBy(driver => driver.Id)
            .Select(driver => new ItineraryExportDriver(
                driver.FullName,
                driver.PhoneNumber,
                driver.LicenseNumber,
                driver.Notes))
            .ToListAsync(cancellationToken);

        var vehicles = await _context.ItineraryVehicles
            .AsNoTracking()
            .Where(vehicle => vehicle.ItineraryId == id && vehicle.IsActive)
            .OrderBy(vehicle => vehicle.Id)
            .Select(vehicle => new ItineraryExportVehicle(
                vehicle.VehicleType,
                vehicle.PlateNumber,
                vehicle.Capacity,
                vehicle.Driver == null ? null : vehicle.Driver.FullName,
                vehicle.Notes))
            .ToListAsync(cancellationToken);

        var stopsMissingCoordinates = stops.Count(stop => stop.Latitude is null || stop.Longitude is null);

        var summary = await ItinerarySummaryLoader.LoadAsync(
            _context, id, stops.Count, stopsMissingCoordinates, cancellationToken);

        var model = new ItineraryExportModel(
            header.Id,
            header.Title,
            header.ProjectName,
            header.StartDate,
            header.EndDate,
            DateTime.UtcNow,
            summary,
            stops,
            crewMembers,
            drivers,
            vehicles);

        var content = _pdfGenerator.Generate(model);
        var fileName = $"itinerary-{header.Id}.pdf";

        return ApplicationResult<ItineraryExportFile>.Success(new ItineraryExportFile(content, fileName));
    }
}

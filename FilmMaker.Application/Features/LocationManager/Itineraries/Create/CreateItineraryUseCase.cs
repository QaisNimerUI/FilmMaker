using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.Create;

public sealed record CreateItineraryRequest(
    string Title,
    DateOnly? StartDate,
    DateOnly? EndDate);

/// <summary>
/// A location manager creates a travel plan for a project they are assigned to. Requires an
/// accepted, active <c>ProjectLocationManagerAssignment</c>; the itinerary is bound to that project.
/// </summary>
public sealed class CreateItineraryUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateItineraryUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ItineraryResponse>> ExecuteAsync(
        long projectId,
        CreateItineraryRequest request,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<ItineraryResponse>.Failure(managerResult.Errors.ToArray());
        }

        var assignmentResult = await AcceptedProjectAssignment.LoadForManagerAsync(
            _context, managerResult.Value!.Id, projectId, cancellationToken);

        if (!assignmentResult.IsSuccess)
        {
            return ApplicationResult<ItineraryResponse>.Failure(assignmentResult.Errors.ToArray());
        }

        var validationError = ItineraryValidation.Title(request.Title)
            ?? ItineraryValidation.DateRange(request.StartDate, request.EndDate);

        if (validationError is not null)
        {
            return ApplicationResult<ItineraryResponse>.Failure(validationError);
        }

        var currentUserId = _currentUserService.UserId;

        var itinerary = new Itinerary
        {
            LocationManagerId = managerResult.Value!.Id,
            ProjectId = projectId,
            Title = request.Title.Trim(),
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.Itineraries.Add(itinerary);
        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.Itineraries
            .AsNoTracking()
            .Where(saved => saved.Id == itinerary.Id)
            .Select(ItineraryProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ItineraryResponse>.Success(response);
    }
}

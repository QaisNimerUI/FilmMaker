using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Assignments.Common;
using FilmMaker.Application.Features.LocationManager.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Assignments.GetById;

public sealed class GetMyAssignmentByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyAssignmentByIdUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<LocationManagerAssignmentResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<LocationManagerAssignmentResponse>.Failure(managerResult.Errors.ToArray());
        }

        var managerId = managerResult.Value!.Id;

        var assignment = await _context.ProjectLocationManagerAssignments
            .AsNoTracking()
            .Where(assignment => assignment.Id == id && assignment.LocationManagerId == managerId)
            .Select(LocationManagerAssignmentProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        return assignment is null
            ? ApplicationResult<LocationManagerAssignmentResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Assignment was not found."))
            : ApplicationResult<LocationManagerAssignmentResponse>.Success(assignment);
    }
}

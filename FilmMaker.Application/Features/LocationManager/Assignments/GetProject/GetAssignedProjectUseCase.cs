using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationManager.Assignments.Common;
using FilmMaker.Application.Features.LocationManager.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationManager.Assignments.GetProject;

public sealed class GetAssignedProjectUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetAssignedProjectUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<AssignedProjectResponse>> ExecuteAsync(
        long assignmentId,
        CancellationToken cancellationToken)
    {
        var managerResult = await CurrentLocationManagerGuard.EnsureCurrentUserIsActiveLocationManagerAsync(
            _context, _currentUserService, cancellationToken);

        if (!managerResult.IsSuccess)
        {
            return ApplicationResult<AssignedProjectResponse>.Failure(managerResult.Errors.ToArray());
        }

        var managerId = managerResult.Value!.Id;

        // Any active assignment (Pending included) lets the manager read the project so they can
        // decide whether to accept. Acting on the project still requires an accepted assignment.
        var project = await _context.ProjectLocationManagerAssignments
            .AsNoTracking()
            .Where(assignment => assignment.Id == assignmentId
                && assignment.LocationManagerId == managerId
                && assignment.IsActive)
            .Select(LocationManagerAssignmentProjections.ToAssignedProject)
            .FirstOrDefaultAsync(cancellationToken);

        return project is null
            ? ApplicationResult<AssignedProjectResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Assignment was not found."))
            : ApplicationResult<AssignedProjectResponse>.Success(project);
    }
}

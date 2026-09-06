using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.Projects.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.Projects.Update;

/// <summary>
/// Partial update: only the fields present in the request are changed. A field left out (or sent
/// as <c>null</c>) keeps its current value.
/// </summary>
public sealed record UpdateProjectRequest(
    long? ProjectTypeId,
    string? ProjectName,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string? Status);

public sealed class UpdateProjectUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateProjectUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ProjectResponse>> ExecuteAsync(
        long id,
        UpdateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<ProjectResponse>.Failure(companyResult.Errors.ToArray());
        }

        var validationError = (request.ProjectName is null ? null : ProjectValidation.Name(request.ProjectName))
            ?? (request.Status is null ? null : ProjectValidation.Status(request.Status));

        if (validationError is not null)
        {
            return ApplicationResult<ProjectResponse>.Failure(validationError);
        }

        var projectResult = await OwnedProject.LoadAsync(_context, id, companyResult.Value!.Id, cancellationToken);
        if (!projectResult.IsSuccess)
        {
            return ApplicationResult<ProjectResponse>.Failure(projectResult.Errors.ToArray());
        }

        var project = projectResult.Value!;

        if (!project.IsActive)
        {
            return ApplicationResult<ProjectResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "An archived project cannot be edited. Restore it first."));
        }

        var effectiveStartDate = request.StartDate ?? project.StartDate;
        var effectiveEndDate = request.EndDate ?? project.EndDate;

        var dateError = ProjectValidation.DateRange(effectiveStartDate, effectiveEndDate);
        if (dateError is not null)
        {
            return ApplicationResult<ProjectResponse>.Failure(dateError);
        }

        if (request.ProjectTypeId is not null)
        {
            var projectTypeError = await CompanyProjectType.ValidateForCompanyAsync(
                _context, companyResult.Value!.Id, request.ProjectTypeId.Value, cancellationToken);

            if (projectTypeError is not null)
            {
                return ApplicationResult<ProjectResponse>.Failure(projectTypeError);
            }

            project.ProjectTypeId = request.ProjectTypeId.Value;
        }

        if (request.ProjectName is not null)
        {
            project.ProjectName = request.ProjectName.Trim();
        }

        if (request.Description is not null)
        {
            project.Description = ProjectValidation.NormalizeOptionalText(request.Description);
        }

        if (request.StartDate is not null)
        {
            project.StartDate = request.StartDate;
        }

        if (request.EndDate is not null)
        {
            project.EndDate = request.EndDate;
        }

        if (request.Status is not null)
        {
            project.Status = request.Status;
        }

        project.UpdatedAt = DateTime.UtcNow;
        project.UpdatedBy = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.Projects
            .AsNoTracking()
            .Where(saved => saved.Id == project.Id)
            .Select(ProjectProjections.ToResponse)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ProjectResponse>.Success(response);
    }
}

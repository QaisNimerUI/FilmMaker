using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.Projects.Common;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.Projects.Create;

public sealed record CreateProjectRequest(
    long ProjectTypeId,
    string ProjectName,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate);

public sealed class CreateProjectUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateProjectUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ProjectResponse>> ExecuteAsync(
        CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<ProjectResponse>.Failure(companyResult.Errors.ToArray());
        }

        var validationError = ProjectValidation.Name(request.ProjectName)
            ?? ProjectValidation.DateRange(request.StartDate, request.EndDate);

        if (validationError is not null)
        {
            return ApplicationResult<ProjectResponse>.Failure(validationError);
        }

        var projectTypeError = await CompanyProjectType.ValidateForCompanyAsync(
            _context, companyResult.Value!.Id, request.ProjectTypeId, cancellationToken);

        if (projectTypeError is not null)
        {
            return ApplicationResult<ProjectResponse>.Failure(projectTypeError);
        }

        var currentUserId = _currentUserService.UserId;

        var project = new Project
        {
            ProductionCompanyId = companyResult.Value!.Id,
            ProjectTypeId = request.ProjectTypeId,
            ProjectName = request.ProjectName.Trim(),
            Description = ProjectValidation.NormalizeOptionalText(request.Description),
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = ProjectStatuses.Draft,
            IsActive = true,
            CreatedBy = currentUserId
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.Projects
            .AsNoTracking()
            .Where(saved => saved.Id == project.Id)
            .Select(ProjectProjections.ToResponse)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ProjectResponse>.Success(response);
    }
}

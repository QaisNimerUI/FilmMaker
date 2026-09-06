using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Features.Lookups.JobTitles.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.JobTitles.GetAll;

public sealed class GetJobTitlesUseCase
{
    private readonly IFilmMakerDbContext _context;

    public GetJobTitlesUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<JobTitleResponse>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        return await _context.JobTitles
            .AsNoTracking()
            .Where(jobTitle => jobTitle.IsActive)
            .OrderBy(jobTitle => jobTitle.Name)
            .Select(jobTitle => new JobTitleResponse(
                jobTitle.Id,
                jobTitle.Name,
                jobTitle.Description,
                jobTitle.IsActive,
                jobTitle.CreatedAt,
                jobTitle.UpdatedAt))
            .ToListAsync(cancellationToken);
    }
}

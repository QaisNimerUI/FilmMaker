using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Features.Lookups.JobTitles.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Lookups.JobTitles.GetById;

public sealed class GetJobTitleByIdUseCase
{
    private readonly IFilmMakerDbContext _context;

    public GetJobTitleByIdUseCase(IFilmMakerDbContext context)
    {
        _context = context;
    }

    public async Task<JobTitleResponse?> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        return await _context.JobTitles
            .AsNoTracking()
            .Where(jobTitle => jobTitle.Id == id && jobTitle.IsActive)
            .Select(jobTitle => new JobTitleResponse(
                jobTitle.Id,
                jobTitle.Name,
                jobTitle.Description,
                jobTitle.IsActive,
                jobTitle.CreatedAt,
                jobTitle.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken);
    }
}

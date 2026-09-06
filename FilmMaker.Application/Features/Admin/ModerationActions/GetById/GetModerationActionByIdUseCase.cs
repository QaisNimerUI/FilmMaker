using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Admin.Common;
using FilmMaker.Application.Features.Admin.ModerationActions.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Admin.ModerationActions.GetById;

/// <summary>One moderation-action log entry.</summary>
public sealed class GetModerationActionByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetModerationActionByIdUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ModerationActionResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var adminResult = await CurrentAdminGuard.EnsureCurrentUserIsActiveAdminAsync(
            _context, _currentUserService, cancellationToken);

        if (!adminResult.IsSuccess)
        {
            return ApplicationResult<ModerationActionResponse>.Failure(adminResult.Errors.ToArray());
        }

        var action = await _context.ModerationActions
            .AsNoTracking()
            .Where(action => action.Id == id && action.IsActive)
            .Select(ModerationActionProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        if (action is null)
        {
            return ApplicationResult<ModerationActionResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Moderation action was not found."));
        }

        return ApplicationResult<ModerationActionResponse>.Success(action);
    }
}

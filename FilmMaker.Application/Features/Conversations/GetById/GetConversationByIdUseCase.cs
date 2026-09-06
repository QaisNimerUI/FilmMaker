using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.Conversations.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Conversations.GetById;

/// <summary>Detail (participant list) of one conversation the current user takes part in.</summary>
public sealed class GetConversationByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetConversationByIdUseCase(IFilmMakerDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ConversationDetailResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var participantResult = await ActiveParticipant.EnsureAsync(_context, id, _currentUserService.UserId, cancellationToken);

        if (!participantResult.IsSuccess)
        {
            return ApplicationResult<ConversationDetailResponse>.Failure(participantResult.Errors.ToArray());
        }

        var detail = await _context.Conversations
            .AsNoTracking()
            .Where(conversation => conversation.Id == id)
            .Select(ConversationProjections.ToDetail)
            .FirstAsync(cancellationToken);

        return ApplicationResult<ConversationDetailResponse>.Success(detail);
    }
}

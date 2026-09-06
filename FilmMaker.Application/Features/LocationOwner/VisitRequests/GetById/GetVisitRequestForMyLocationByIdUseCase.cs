using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationOwner.Common;
using FilmMaker.Application.Features.LocationOwner.VisitRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.VisitRequests.GetById;

public sealed class GetVisitRequestForMyLocationByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetVisitRequestForMyLocationByIdUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<OwnerVisitRequestResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<OwnerVisitRequestResponse>.Failure(ownerResult.Errors.ToArray());
        }

        var ownerId = ownerResult.Value!.Id;

        var request = await _context.VisitRequests
            .AsNoTracking()
            .Where(request => request.Id == id && request.Location.LocationOwnerId == ownerId)
            .Select(OwnerVisitRequestProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        return request is null
            ? ApplicationResult<OwnerVisitRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Visit request was not found."))
            : ApplicationResult<OwnerVisitRequestResponse>.Success(request);
    }
}

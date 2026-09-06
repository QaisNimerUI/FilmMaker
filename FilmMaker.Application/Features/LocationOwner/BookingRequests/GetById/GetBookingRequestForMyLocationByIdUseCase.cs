using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.LocationOwner.BookingRequests.Common;
using FilmMaker.Application.Features.LocationOwner.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.LocationOwner.BookingRequests.GetById;

public sealed class GetBookingRequestForMyLocationByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetBookingRequestForMyLocationByIdUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<OwnerBookingRequestResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var ownerResult = await CurrentLocationOwnerGuard.EnsureCurrentUserIsActiveLocationOwnerAsync(
            _context, _currentUserService, cancellationToken);

        if (!ownerResult.IsSuccess)
        {
            return ApplicationResult<OwnerBookingRequestResponse>.Failure(ownerResult.Errors.ToArray());
        }

        var ownerId = ownerResult.Value!.Id;

        var request = await _context.BookingRequests
            .AsNoTracking()
            .Where(request => request.Id == id && request.Location.LocationOwnerId == ownerId)
            .Select(OwnerBookingRequestProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        return request is null
            ? ApplicationResult<OwnerBookingRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Booking request was not found."))
            : ApplicationResult<OwnerBookingRequestResponse>.Success(request);
    }
}

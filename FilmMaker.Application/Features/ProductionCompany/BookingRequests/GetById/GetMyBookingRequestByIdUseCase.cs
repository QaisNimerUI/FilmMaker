using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ProductionCompany.BookingRequests.Common;
using FilmMaker.Application.Features.ProductionCompany.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.BookingRequests.GetById;

public sealed class GetMyBookingRequestByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyBookingRequestByIdUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<BookingRequestResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<BookingRequestResponse>.Failure(companyResult.Errors.ToArray());
        }

        var companyId = companyResult.Value!.Id;

        var request = await _context.BookingRequests
            .AsNoTracking()
            .Where(request => request.Id == id && request.ProductionCompanyId == companyId)
            .Select(BookingRequestProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        return request is null
            ? ApplicationResult<BookingRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Booking request was not found."))
            : ApplicationResult<BookingRequestResponse>.Success(request);
    }
}

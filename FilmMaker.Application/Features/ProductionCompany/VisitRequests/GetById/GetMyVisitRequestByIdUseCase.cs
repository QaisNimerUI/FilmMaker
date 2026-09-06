using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.VisitRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.VisitRequests.GetById;

public sealed class GetMyVisitRequestByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyVisitRequestByIdUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<VisitRequestResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<VisitRequestResponse>.Failure(companyResult.Errors.ToArray());
        }

        var companyId = companyResult.Value!.Id;

        var request = await _context.VisitRequests
            .AsNoTracking()
            .Where(request => request.Id == id && request.ProductionCompanyId == companyId)
            .Select(VisitRequestProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        return request is null
            ? ApplicationResult<VisitRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Visit request was not found."))
            : ApplicationResult<VisitRequestResponse>.Success(request);
    }
}

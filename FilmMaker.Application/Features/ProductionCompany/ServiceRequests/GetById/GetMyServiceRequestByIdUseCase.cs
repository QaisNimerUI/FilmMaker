using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Features.ProductionCompany.Common;
using FilmMaker.Application.Features.ProductionCompany.ServiceRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ProductionCompany.ServiceRequests.GetById;

public sealed class GetMyServiceRequestByIdUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMyServiceRequestByIdUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<ServiceRequestResponse>> ExecuteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var companyResult = await CurrentProductionCompanyGuard.EnsureCurrentUserIsActiveProductionCompanyAsync(
            _context, _currentUserService, cancellationToken);

        if (!companyResult.IsSuccess)
        {
            return ApplicationResult<ServiceRequestResponse>.Failure(companyResult.Errors.ToArray());
        }

        var companyId = companyResult.Value!.Id;

        var request = await _context.ServiceRequests
            .AsNoTracking()
            .Where(request => request.Id == id && request.ProductionCompanyId == companyId)
            .Select(ServiceRequestProjections.ToDetail)
            .FirstOrDefaultAsync(cancellationToken);

        return request is null
            ? ApplicationResult<ServiceRequestResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Service request was not found."))
            : ApplicationResult<ServiceRequestResponse>.Success(request);
    }
}

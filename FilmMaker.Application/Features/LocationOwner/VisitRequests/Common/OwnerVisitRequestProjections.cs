using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.LocationOwner.VisitRequests.Common;

internal static class OwnerVisitRequestProjections
{
    public static readonly Expression<Func<VisitRequest, OwnerVisitRequestSummaryResponse>> ToSummary =
        request => new OwnerVisitRequestSummaryResponse(
            request.Id,
            request.LocationId,
            request.Location.Name,
            request.ProjectId,
            request.Project.ProjectName,
            request.ProductionCompany.ProductionCompanyName,
            request.RequestedDate,
            request.Status,
            request.CreatedAt);

    public static readonly Expression<Func<VisitRequest, OwnerVisitRequestResponse>> ToDetail =
        request => new OwnerVisitRequestResponse(
            request.Id,
            request.LocationId,
            request.Location.Name,
            request.ProjectId,
            request.Project.ProjectName,
            request.ProductionCompany.ProductionCompanyName,
            request.RequestedByUser.Email,
            request.RequestedDate,
            request.RequestDetails,
            request.Status,
            request.CreatedAt,
            request.UpdatedAt);
}

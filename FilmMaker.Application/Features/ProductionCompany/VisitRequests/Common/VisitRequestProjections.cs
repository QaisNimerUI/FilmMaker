using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.ProductionCompany.VisitRequests.Common;

internal static class VisitRequestProjections
{
    public static readonly Expression<Func<VisitRequest, VisitRequestSummaryResponse>> ToSummary =
        request => new VisitRequestSummaryResponse(
            request.Id,
            request.ProjectId,
            request.Project.ProjectName,
            request.LocationId,
            request.Location.Name,
            request.RequestedDate,
            request.Status,
            request.CreatedAt);

    public static readonly Expression<Func<VisitRequest, VisitRequestResponse>> ToDetail =
        request => new VisitRequestResponse(
            request.Id,
            request.ProjectId,
            request.Project.ProjectName,
            request.LocationId,
            request.Location.Name,
            request.Location.LocationOwner.FullName,
            request.RequestedDate,
            request.RequestDetails,
            request.Status,
            request.CreatedAt,
            request.UpdatedAt);
}

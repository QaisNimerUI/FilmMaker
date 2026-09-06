using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.ProductionCompany.ServiceRequests.Common;

internal static class ServiceRequestProjections
{
    public static readonly Expression<Func<ServiceRequest, ServiceRequestSummaryResponse>> ToSummary =
        request => new ServiceRequestSummaryResponse(
            request.Id,
            request.ProjectId,
            request.Project.ProjectName,
            request.LocationId,
            request.Location.Name,
            request.ServiceTypeId,
            request.ServiceType.Name,
            request.StartDate,
            request.EndDate,
            request.CreatedAt);

    public static readonly Expression<Func<ServiceRequest, ServiceRequestResponse>> ToDetail =
        request => new ServiceRequestResponse(
            request.Id,
            request.ProjectId,
            request.Project.ProjectName,
            request.LocationId,
            request.Location.Name,
            request.ServiceTypeId,
            request.ServiceType.Name,
            request.RequestDetails,
            request.StartDate,
            request.EndDate,
            request.IsActive,
            request.CreatedAt,
            request.UpdatedAt);
}

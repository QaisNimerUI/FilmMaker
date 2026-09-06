using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.ServiceProviderRequests.Common;

internal static class ServiceProviderRequestProjections
{
    public static readonly Expression<Func<ServiceProviderRequest, ServiceProviderRequestSummaryResponse>> ToSummary =
        request => new ServiceProviderRequestSummaryResponse(
            request.Id,
            request.ServiceRequestId,
            request.ServiceProviderId,
            request.ServiceProvider.FullName,
            request.ServiceId,
            request.Service.Name,
            request.SentByRole,
            request.Status,
            request.SentAt,
            request.RespondedAt);

    public static readonly Expression<Func<ServiceProviderRequest, ServiceProviderRequestResponse>> ToDetail =
        request => new ServiceProviderRequestResponse(
            request.Id,
            request.ServiceRequestId,
            request.ServiceProviderId,
            request.ServiceProvider.FullName,
            request.ServiceId,
            request.Service.Name,
            request.SentByUserId,
            request.SentByRole,
            request.Status,
            request.RejectionReason,
            request.SentAt,
            request.RespondedAt,
            request.ServiceRequest.ProjectId,
            request.ServiceRequest.Project.ProjectName,
            request.ServiceRequest.LocationId,
            request.ServiceRequest.Location.Name,
            request.ServiceRequest.ProductionCompanyId,
            request.ServiceRequest.ProductionCompany.ProductionCompanyName,
            request.ServiceRequest.RequestDetails,
            request.ServiceRequest.StartDate,
            request.ServiceRequest.EndDate,
            request.CreatedAt,
            request.UpdatedAt);
}

using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.LocationOwner.BookingRequests.Common;

internal static class OwnerBookingRequestProjections
{
    public static readonly Expression<Func<BookingRequest, OwnerBookingRequestSummaryResponse>> ToSummary =
        request => new OwnerBookingRequestSummaryResponse(
            request.Id,
            request.LocationId,
            request.Location.Name,
            request.ProjectId,
            request.Project.ProjectName,
            request.ProductionCompany.ProductionCompanyName,
            request.StartDate,
            request.EndDate,
            request.Status,
            request.CreatedAt);

    public static readonly Expression<Func<BookingRequest, OwnerBookingRequestResponse>> ToDetail =
        request => new OwnerBookingRequestResponse(
            request.Id,
            request.LocationId,
            request.Location.Name,
            request.ProjectId,
            request.Project.ProjectName,
            request.ProductionCompany.ProductionCompanyName,
            request.RequestedByUser.Email,
            request.StartDate,
            request.EndDate,
            request.RequestDetails,
            request.Status,
            request.CreatedAt,
            request.UpdatedAt);
}

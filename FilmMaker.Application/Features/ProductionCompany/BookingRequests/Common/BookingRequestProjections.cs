using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.ProductionCompany.BookingRequests.Common;

internal static class BookingRequestProjections
{
    public static readonly Expression<Func<BookingRequest, BookingRequestSummaryResponse>> ToSummary =
        request => new BookingRequestSummaryResponse(
            request.Id,
            request.ProjectId,
            request.Project.ProjectName,
            request.LocationId,
            request.Location.Name,
            request.StartDate,
            request.EndDate,
            request.Status,
            request.CreatedAt);

    public static readonly Expression<Func<BookingRequest, BookingRequestResponse>> ToDetail =
        request => new BookingRequestResponse(
            request.Id,
            request.ProjectId,
            request.Project.ProjectName,
            request.LocationId,
            request.Location.Name,
            request.Location.LocationOwner.FullName,
            request.StartDate,
            request.EndDate,
            request.RequestDetails,
            request.Status,
            request.CreatedAt,
            request.UpdatedAt);
}

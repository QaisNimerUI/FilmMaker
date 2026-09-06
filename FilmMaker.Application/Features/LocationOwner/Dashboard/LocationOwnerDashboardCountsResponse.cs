namespace FilmMaker.Application.Features.LocationOwner.Dashboard;

public sealed record LocationOwnerDashboardCountsResponse(
    int ActiveLocations,
    int ArchivedLocations,
    int PendingBookingRequests,
    int PendingVisitRequests);

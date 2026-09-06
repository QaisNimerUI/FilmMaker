namespace FilmMaker.Application.Features.ProductionCompany.Dashboard;

public sealed record ProductionCompanyDashboardCountsResponse(
    int BookedSites,
    int VisitedSites,
    int PendingBookingSites,
    int RejectedBookingSites,
    int Projects);

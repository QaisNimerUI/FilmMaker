namespace FilmMaker.Application.Features.ProductionCompany.Projects.Common;

public sealed record ProjectStateResponse(
    string Message,
    long Id,
    bool IsActive);

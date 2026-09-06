using FilmMaker.Application.Features.LocationManager.Itineraries.Export;

namespace FilmMaker.Application.Abstractions.Documents;

/// <summary>
/// Renders an <see cref="ItineraryExportModel"/> to a PDF byte array. The implementation lives in
/// the API layer so the Application layer keeps no dependency on a rendering library.
/// </summary>
public interface IItineraryPdfGenerator
{
    byte[] Generate(ItineraryExportModel model);
}

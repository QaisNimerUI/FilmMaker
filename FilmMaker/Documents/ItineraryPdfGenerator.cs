using FilmMaker.Application.Abstractions.Documents;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.Export;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace FilmMaker.API.Documents;

/// <summary>
/// Renders an itinerary to a single-page-flow PDF using QuestPDF (Community licence). One section
/// per collection; empty collections render a short "none" line so the document stays predictable.
/// </summary>
public sealed class ItineraryPdfGenerator : IItineraryPdfGenerator
{
    static ItineraryPdfGenerator()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Generate(ItineraryExportModel model)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(36);
                page.Size(PageSizes.A4);
                page.DefaultTextStyle(text => text.FontSize(10).FontColor(Colors.Grey.Darken4));

                page.Header().Column(header =>
                {
                    header.Item().Text(model.Title).FontSize(18).Bold();

                    var subtitle = new List<string>();
                    if (!string.IsNullOrWhiteSpace(model.ProjectName))
                    {
                        subtitle.Add($"Project: {model.ProjectName}");
                    }

                    subtitle.Add($"Dates: {FormatDateRange(model.StartDate, model.EndDate)}");
                    header.Item().Text(string.Join("   |   ", subtitle)).FontSize(10).FontColor(Colors.Grey.Darken1);
                });

                page.Content().PaddingVertical(12).Column(content =>
                {
                    content.Spacing(16);

                    content.Item().Element(section => SummarySection(section, model.Summary));
                    content.Item().Element(section => StopsSection(section, model.Stops));
                    content.Item().Element(section => CrewSection(section, model.CrewMembers));
                    content.Item().Element(section => DriversSection(section, model.Drivers));
                    content.Item().Element(section => VehiclesSection(section, model.Vehicles));
                });

                page.Footer().AlignRight().Text(text =>
                {
                    text.Span("Generated ").FontSize(8).FontColor(Colors.Grey.Medium);
                    text.Span($"{model.GeneratedAtUtc:yyyy-MM-dd HH:mm} UTC").FontSize(8).FontColor(Colors.Grey.Medium);
                    text.Span("  ·  page ").FontSize(8).FontColor(Colors.Grey.Medium);
                    text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Medium);
                    text.Span(" / ").FontSize(8).FontColor(Colors.Grey.Medium);
                    text.TotalPages().FontSize(8).FontColor(Colors.Grey.Medium);
                });
            });
        }).GeneratePdf();
    }

    private static void SummarySection(IContainer container, ItinerarySummary summary)
    {
        container.Column(column =>
        {
            column.Item().Text("Summary").FontSize(13).Bold();

            column.Item().PaddingTop(4).Text(
                $"People: {summary.PeopleCount} ({summary.CrewCount} crew + {summary.DriverCount} drivers)   |   " +
                $"Vehicles: {summary.VehicleCount}   |   Total seats: {summary.TotalVehicleCapacity}");

            if (summary.Warnings.Count == 0)
            {
                column.Item().PaddingTop(4).Text("No issues detected.").FontColor(Colors.Green.Darken2);
                return;
            }

            column.Item().PaddingTop(6).Text("Checks").SemiBold().FontSize(10);
            foreach (var warning in summary.Warnings)
            {
                column.Item().Text($"- {warning}").FontColor(Colors.Red.Darken2);
            }
        });
    }

    private static void StopsSection(IContainer container, IReadOnlyList<ItineraryExportStop> stops)
    {
        container.Column(column =>
        {
            column.Item().Text($"Stops ({stops.Count})").FontSize(13).Bold();

            if (stops.Count == 0)
            {
                column.Item().PaddingTop(4).Text("No stops added.").Italic().FontColor(Colors.Grey.Medium);
                return;
            }

            column.Item().PaddingTop(4).Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(28);
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(4);
                });

                HeaderRow(table, "#", "Place", "Coordinates", "Visit", "Notes / times");

                foreach (var stop in stops)
                {
                    var times = FormatTimeRange(stop.ArrivalTime, stop.DepartureTime);
                    var notes = string.IsNullOrWhiteSpace(stop.Notes)
                        ? times
                        : (times.Length == 0 ? stop.Notes : $"{stop.Notes} ({times})");

                    BodyCell(table, stop.StopOrder.ToString());
                    BodyCell(table, stop.Name ?? "-");
                    BodyCell(table, FormatCoordinates(stop.Latitude, stop.Longitude));
                    BodyCell(table, stop.VisitDate?.ToString("yyyy-MM-dd") ?? "-");
                    BodyCell(table, string.IsNullOrWhiteSpace(notes) ? "-" : notes);
                }
            });
        });
    }

    private static void CrewSection(IContainer container, IReadOnlyList<ItineraryExportCrewMember> crewMembers)
    {
        container.Column(column =>
        {
            column.Item().Text($"Crew ({crewMembers.Count})").FontSize(13).Bold();

            if (crewMembers.Count == 0)
            {
                column.Item().PaddingTop(4).Text("No crew members added.").Italic().FontColor(Colors.Grey.Medium);
                return;
            }

            column.Item().PaddingTop(4).Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(4);
                });

                HeaderRow(table, "Name", "Job title", "Phone", "Notes");

                foreach (var crewMember in crewMembers)
                {
                    BodyCell(table, crewMember.FullName);
                    BodyCell(table, crewMember.JobTitleName);
                    BodyCell(table, crewMember.PhoneNumber ?? "-");
                    BodyCell(table, crewMember.Notes ?? "-");
                }
            });
        });
    }

    private static void DriversSection(IContainer container, IReadOnlyList<ItineraryExportDriver> drivers)
    {
        container.Column(column =>
        {
            column.Item().Text($"Drivers ({drivers.Count})").FontSize(13).Bold();

            if (drivers.Count == 0)
            {
                column.Item().PaddingTop(4).Text("No drivers added.").Italic().FontColor(Colors.Grey.Medium);
                return;
            }

            column.Item().PaddingTop(4).Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(4);
                });

                HeaderRow(table, "Name", "Phone", "Licence", "Notes");

                foreach (var driver in drivers)
                {
                    BodyCell(table, driver.FullName);
                    BodyCell(table, driver.PhoneNumber ?? "-");
                    BodyCell(table, driver.LicenseNumber ?? "-");
                    BodyCell(table, driver.Notes ?? "-");
                }
            });
        });
    }

    private static void VehiclesSection(IContainer container, IReadOnlyList<ItineraryExportVehicle> vehicles)
    {
        container.Column(column =>
        {
            column.Item().Text($"Vehicles ({vehicles.Count})").FontSize(13).Bold();

            if (vehicles.Count == 0)
            {
                column.Item().PaddingTop(4).Text("No vehicles added.").Italic().FontColor(Colors.Grey.Medium);
                return;
            }

            column.Item().PaddingTop(4).Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(1);
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(3);
                });

                HeaderRow(table, "Type", "Plate", "Seats", "Driver", "Notes");

                foreach (var vehicle in vehicles)
                {
                    BodyCell(table, vehicle.VehicleType);
                    BodyCell(table, vehicle.PlateNumber);
                    BodyCell(table, vehicle.Capacity?.ToString() ?? "-");
                    BodyCell(table, vehicle.DriverName ?? "-");
                    BodyCell(table, vehicle.Notes ?? "-");
                }
            });
        });
    }

    private static void HeaderRow(TableDescriptor table, params string[] headings)
    {
        foreach (var heading in headings)
        {
            table.Cell()
                .Background(Colors.Grey.Lighten3)
                .Padding(4)
                .Text(heading).SemiBold().FontSize(9);
        }
    }

    private static void BodyCell(TableDescriptor table, string value)
    {
        table.Cell()
            .BorderBottom(0.5f)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(4)
            .Text(value).FontSize(9);
    }

    private static string FormatDateRange(DateOnly? startDate, DateOnly? endDate)
    {
        if (startDate is null && endDate is null)
        {
            return "not set";
        }

        return $"{startDate?.ToString("yyyy-MM-dd") ?? "?"} to {endDate?.ToString("yyyy-MM-dd") ?? "?"}";
    }

    private static string FormatTimeRange(TimeOnly? arrivalTime, TimeOnly? departureTime)
    {
        if (arrivalTime is null && departureTime is null)
        {
            return string.Empty;
        }

        return $"{arrivalTime?.ToString("HH:mm") ?? "?"}-{departureTime?.ToString("HH:mm") ?? "?"}";
    }

    private static string FormatCoordinates(decimal? latitude, decimal? longitude)
    {
        if (latitude is null || longitude is null)
        {
            return "-";
        }

        return $"{latitude.Value:0.######}, {longitude.Value:0.######}";
    }
}

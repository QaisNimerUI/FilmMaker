using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ItineraryStop
{
    public long Id { get; set; }

    public long ItineraryId { get; set; }

    public long? LocationId { get; set; }

    public string? ExternalLocationName { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public DateOnly? VisitDate { get; set; }

    public TimeOnly? ArrivalTime { get; set; }

    public TimeOnly? DepartureTime { get; set; }

    public int StopOrder { get; set; }

    public string? Notes { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual Itinerary Itinerary { get; set; } = null!;

    public virtual Location? Location { get; set; }
}

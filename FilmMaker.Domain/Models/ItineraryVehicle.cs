using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ItineraryVehicle
{
    public long Id { get; set; }

    public long ItineraryId { get; set; }

    public long? DriverId { get; set; }

    public string VehicleType { get; set; } = null!;

    public string PlateNumber { get; set; } = null!;

    public int? Capacity { get; set; }

    public string? Notes { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ItineraryDriver? Driver { get; set; }

    public virtual Itinerary Itinerary { get; set; } = null!;
}

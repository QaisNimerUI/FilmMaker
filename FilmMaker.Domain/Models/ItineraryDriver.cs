using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ItineraryDriver
{
    public long Id { get; set; }

    public long ItineraryId { get; set; }

    public string FullName { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string? LicenseNumber { get; set; }

    public string? Notes { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual Itinerary Itinerary { get; set; } = null!;

    public virtual ICollection<ItineraryVehicle> ItineraryVehicles { get; set; } = new List<ItineraryVehicle>();
}

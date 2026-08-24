using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class Itinerary
{
    public long Id { get; set; }

    public long LocationManagerId { get; set; }

    public long? ProjectId { get; set; }

    public string Title { get; set; } = null!;

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<ItineraryCrewMember> ItineraryCrewMembers { get; set; } = new List<ItineraryCrewMember>();

    public virtual ICollection<ItineraryDriver> ItineraryDrivers { get; set; } = new List<ItineraryDriver>();

    public virtual ICollection<ItineraryStop> ItineraryStops { get; set; } = new List<ItineraryStop>();

    public virtual ICollection<ItineraryVehicle> ItineraryVehicles { get; set; } = new List<ItineraryVehicle>();

    public virtual LocationManagerProfile LocationManager { get; set; } = null!;

    public virtual Project? Project { get; set; }
}

using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class Location
{
    public long Id { get; set; }

    public long LocationOwnerId { get; set; }

    public long LocationTypeId { get; set; }

    public long CityId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Address { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public decimal? DailyPrice { get; set; }

    public decimal? HourlyPrice { get; set; }

    public bool IsThisLocationPublic { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<BookingRequest> BookingRequests { get; set; } = new List<BookingRequest>();

    public virtual City City { get; set; } = null!;

    public virtual ICollection<ItineraryStop> ItineraryStops { get; set; } = new List<ItineraryStop>();

    public virtual ICollection<LocationManagementAssignment> LocationManagementAssignments { get; set; } = new List<LocationManagementAssignment>();

    public virtual ICollection<LocationMedium> LocationMedia { get; set; } = new List<LocationMedium>();

    public virtual LocationOwnerProfile LocationOwner { get; set; } = null!;

    public virtual LocationType LocationType { get; set; } = null!;

    public virtual ICollection<ServiceBooking> ServiceBookings { get; set; } = new List<ServiceBooking>();

    public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

    public virtual ICollection<VisitRequest> VisitRequests { get; set; } = new List<VisitRequest>();
}

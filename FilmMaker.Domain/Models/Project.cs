using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class Project
{
    public long Id { get; set; }

    public long ProductionCompanyId { get; set; }

    public long ProjectTypeId { get; set; }

    public string ProjectName { get; set; } = null!;

    public string? Description { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string Status { get; set; } = null!;

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<BookingRequest> BookingRequests { get; set; } = new List<BookingRequest>();

    public virtual ICollection<Itinerary> Itineraries { get; set; } = new List<Itinerary>();

    public virtual ProductionCompanyProfile ProductionCompany { get; set; } = null!;

    public virtual ICollection<ProjectLocationManagerAssignment> ProjectLocationManagerAssignments { get; set; } = new List<ProjectLocationManagerAssignment>();

    public virtual ProjectType ProjectType { get; set; } = null!;

    public virtual ICollection<ServiceBooking> ServiceBookings { get; set; } = new List<ServiceBooking>();

    public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

    public virtual ICollection<VisitRequest> VisitRequests { get; set; } = new List<VisitRequest>();
}

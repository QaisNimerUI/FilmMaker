using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ServiceRequest
{
    public long Id { get; set; }

    public long ProjectId { get; set; }

    public long ProductionCompanyId { get; set; }

    public long LocationId { get; set; }

    public long ServiceTypeId { get; set; }

    public long RequestedByUserId { get; set; }

    public long? ProjectAssignmentId { get; set; }

    public long? AssignedLocationManagerId { get; set; }

    public string? RequestDetails { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual LocationManagerProfile? AssignedLocationManager { get; set; }

    public virtual Location Location { get; set; } = null!;

    public virtual ProductionCompanyProfile ProductionCompany { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;

    public virtual ProjectLocationManagerAssignment? ProjectAssignment { get; set; }

    public virtual User RequestedByUser { get; set; } = null!;

    public virtual ICollection<ServiceBooking> ServiceBookings { get; set; } = new List<ServiceBooking>();

    public virtual ICollection<ServiceProviderRequest> ServiceProviderRequests { get; set; } = new List<ServiceProviderRequest>();

    public virtual ServiceType ServiceType { get; set; } = null!;
}

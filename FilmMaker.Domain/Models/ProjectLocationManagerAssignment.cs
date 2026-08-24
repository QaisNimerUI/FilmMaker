using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ProjectLocationManagerAssignment
{
    public long Id { get; set; }

    public long ProjectId { get; set; }

    public long LocationManagerId { get; set; }

    public long AssignedByProductionCompanyId { get; set; }

    public string Status { get; set; } = null!;

    public string? AssignmentMessage { get; set; }

    public DateTime AssignedAt { get; set; }

    public DateTime? RespondedAt { get; set; }

    public DateTime? AcceptedAt { get; set; }

    public DateTime? RejectedAt { get; set; }

    public DateTime? EndedAt { get; set; }

    public string? RejectionReason { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ProductionCompanyProfile AssignedByProductionCompany { get; set; } = null!;

    public virtual ICollection<BookingRequest> BookingRequests { get; set; } = new List<BookingRequest>();

    public virtual LocationManagerProfile LocationManager { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;

    public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

    public virtual ICollection<VisitRequest> VisitRequests { get; set; } = new List<VisitRequest>();
}

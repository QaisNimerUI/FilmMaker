using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class BookingRequest
{
    public long Id { get; set; }

    public long ProjectId { get; set; }

    public long ProductionCompanyId { get; set; }

    public long LocationId { get; set; }

    public long RequestedByUserId { get; set; }

    public long? ProjectAssignmentId { get; set; }

    public long RecipientUserId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public string? RequestDetails { get; set; }

    public string Status { get; set; } = null!;

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<CancellationRequest> CancellationRequests { get; set; } = new List<CancellationRequest>();

    public virtual ICollection<DigitalContract> DigitalContracts { get; set; } = new List<DigitalContract>();

    public virtual Location Location { get; set; } = null!;

    public virtual ProductionCompanyProfile ProductionCompany { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;

    public virtual ProjectLocationManagerAssignment? ProjectAssignment { get; set; }

    public virtual User RecipientUser { get; set; } = null!;

    public virtual User RequestedByUser { get; set; } = null!;
}

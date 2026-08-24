using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class LocationManagementAssignment
{
    public long Id { get; set; }

    public long LocationManagerId { get; set; }

    public long LocationId { get; set; }

    public string? RequestMessage { get; set; }

    public string Status { get; set; } = null!;

    public DateTime RequestedAt { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public DateTime? RejectedAt { get; set; }

    public long? ApprovedByOwnerId { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual LocationOwnerProfile? ApprovedByOwner { get; set; }

    public virtual Location Location { get; set; } = null!;

    public virtual LocationManagerProfile LocationManager { get; set; } = null!;
}

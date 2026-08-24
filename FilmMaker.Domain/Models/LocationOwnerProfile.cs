using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class LocationOwnerProfile
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Iban { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<LocationManagementAssignment> LocationManagementAssignments { get; set; } = new List<LocationManagementAssignment>();

    public virtual ICollection<Location> Locations { get; set; } = new List<Location>();

    public virtual User User { get; set; } = null!;
}

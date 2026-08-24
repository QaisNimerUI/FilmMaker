using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ServiceType
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<ServiceProviderProfile> ServiceProviderProfiles { get; set; } = new List<ServiceProviderProfile>();

    public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}

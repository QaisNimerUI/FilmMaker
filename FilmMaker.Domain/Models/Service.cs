using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class Service
{
    public long Id { get; set; }

    public long ServiceProviderId { get; set; }

    public long ServiceTypeId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal? StartingPrice { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<ServiceBooking> ServiceBookings { get; set; } = new List<ServiceBooking>();

    public virtual ICollection<ServiceImage> ServiceImages { get; set; } = new List<ServiceImage>();

    public virtual ServiceProviderProfile ServiceProvider { get; set; } = null!;

    public virtual ICollection<ServiceProviderRequest> ServiceProviderRequests { get; set; } = new List<ServiceProviderRequest>();

    public virtual ServiceType ServiceType { get; set; } = null!;
}

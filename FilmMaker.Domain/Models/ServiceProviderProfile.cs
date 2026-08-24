using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ServiceProviderProfile
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Iban { get; set; }

    public long ServiceTypeId { get; set; }

    public string? Description { get; set; }

    public decimal? StartingPrice { get; set; }

    public string? ProfileImage { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<ServiceBooking> ServiceBookings { get; set; } = new List<ServiceBooking>();

    public virtual ICollection<ServiceProviderCity> ServiceProviderCities { get; set; } = new List<ServiceProviderCity>();

    public virtual ICollection<ServiceProviderRequest> ServiceProviderRequests { get; set; } = new List<ServiceProviderRequest>();

    public virtual ServiceType ServiceType { get; set; } = null!;

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();

    public virtual User User { get; set; } = null!;
}

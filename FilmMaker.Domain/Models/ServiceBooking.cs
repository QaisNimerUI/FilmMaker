using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ServiceBooking
{
    public long Id { get; set; }

    public long ServiceRequestId { get; set; }

    public long ServiceProviderId { get; set; }

    public long ServiceId { get; set; }

    public long ProjectId { get; set; }

    public long LocationId { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public decimal? AgreedPrice { get; set; }

    public string Status { get; set; } = null!;

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual Location Location { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;

    public virtual ServiceProviderProfile ServiceProvider { get; set; } = null!;

    public virtual ServiceRequest ServiceRequest { get; set; } = null!;
}

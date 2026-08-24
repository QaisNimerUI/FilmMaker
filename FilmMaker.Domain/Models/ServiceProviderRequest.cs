using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ServiceProviderRequest
{
    public long Id { get; set; }

    public long ServiceRequestId { get; set; }

    public long ServiceProviderId { get; set; }

    public long ServiceId { get; set; }

    public long SentByUserId { get; set; }

    public string SentByRole { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime SentAt { get; set; }

    public DateTime? RespondedAt { get; set; }

    public string? RejectionReason { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual User SentByUser { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;

    public virtual ServiceProviderProfile ServiceProvider { get; set; } = null!;

    public virtual ServiceRequest ServiceRequest { get; set; } = null!;
}

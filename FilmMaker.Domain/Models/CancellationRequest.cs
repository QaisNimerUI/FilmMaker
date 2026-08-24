using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class CancellationRequest
{
    public long Id { get; set; }

    public long BookingRequestId { get; set; }

    public long RequestedByUserId { get; set; }

    public string? Reason { get; set; }

    public DateTime RequestedAt { get; set; }

    public string CancellationStatus { get; set; } = null!;

    public decimal? RefundAmount { get; set; }

    public decimal? DeductedAmount { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual BookingRequest BookingRequest { get; set; } = null!;

    public virtual User RequestedByUser { get; set; } = null!;
}

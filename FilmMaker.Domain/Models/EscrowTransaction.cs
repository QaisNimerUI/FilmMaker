using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class EscrowTransaction
{
    public long Id { get; set; }

    public long PaymentId { get; set; }

    public decimal Amount { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? HeldAt { get; set; }

    public DateTime? ReleasedAt { get; set; }

    public DateTime? RefundedAt { get; set; }

    public long RecipientUserId { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual Payment Payment { get; set; } = null!;

    public virtual User RecipientUser { get; set; } = null!;
}

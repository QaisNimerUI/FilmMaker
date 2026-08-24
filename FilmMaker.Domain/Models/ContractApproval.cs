using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ContractApproval
{
    public long Id { get; set; }

    public long ContractId { get; set; }

    public long UserId { get; set; }

    public string PartyRole { get; set; } = null!;

    public string ApprovalStatus { get; set; } = null!;

    public DateTime? ApprovedAt { get; set; }

    public string? RejectionReason { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual DigitalContract Contract { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class DigitalContract
{
    public long Id { get; set; }

    public long BookingRequestId { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual BookingRequest BookingRequest { get; set; } = null!;

    public virtual ICollection<ContractApproval> ContractApprovals { get; set; } = new List<ContractApproval>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

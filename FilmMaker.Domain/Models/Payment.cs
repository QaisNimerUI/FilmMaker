using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class Payment
{
    public long Id { get; set; }

    public long ContractId { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual DigitalContract Contract { get; set; } = null!;

    public virtual ICollection<EscrowTransaction> EscrowTransactions { get; set; } = new List<EscrowTransaction>();
}

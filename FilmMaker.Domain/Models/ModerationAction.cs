using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ModerationAction
{
    public long Id { get; set; }

    public long AdminId { get; set; }

    public string TargetEntityType { get; set; } = null!;

    public long TargetEntityId { get; set; }

    public string ActionType { get; set; } = null!;

    public string? Reason { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual AdminProfile Admin { get; set; } = null!;
}

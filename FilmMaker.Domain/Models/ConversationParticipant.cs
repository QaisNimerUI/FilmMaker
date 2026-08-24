using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ConversationParticipant
{
    public long Id { get; set; }

    public long ConversationId { get; set; }

    public long UserId { get; set; }

    public DateTime JoinedAt { get; set; }

    public DateTime? LeftAt { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual Conversation Conversation { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}

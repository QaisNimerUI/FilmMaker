using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class Message
{
    public long Id { get; set; }

    public long ConversationId { get; set; }

    public long SenderUserId { get; set; }

    public string MessageContent { get; set; } = null!;

    public DateTime SentAt { get; set; }

    public bool IsRead { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual Conversation Conversation { get; set; } = null!;

    public virtual User SenderUser { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class VerificationRequest
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public long? ReviewedByAdminId { get; set; }

    public string IdentityDocumentUrl { get; set; } = null!;

    public string IbanDocumentUrl { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime SubmittedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public string? RejectionReason { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual AdminProfile? ReviewedByAdmin { get; set; }

    public virtual User User { get; set; } = null!;
}

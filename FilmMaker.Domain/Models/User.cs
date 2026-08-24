using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class User
{
    public long Id { get; set; }

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string Role { get; set; } = null!;

    public bool IsVerified { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual AdminProfile? AdminProfile { get; set; }

    public virtual ICollection<BookingRequest> BookingRequestRecipientUsers { get; set; } = new List<BookingRequest>();

    public virtual ICollection<BookingRequest> BookingRequestRequestedByUsers { get; set; } = new List<BookingRequest>();

    public virtual ICollection<CancellationRequest> CancellationRequests { get; set; } = new List<CancellationRequest>();

    public virtual ICollection<ContractApproval> ContractApprovals { get; set; } = new List<ContractApproval>();

    public virtual ICollection<ConversationParticipant> ConversationParticipants { get; set; } = new List<ConversationParticipant>();

    public virtual ICollection<EscrowTransaction> EscrowTransactions { get; set; } = new List<EscrowTransaction>();

    public virtual LocationManagerProfile? LocationManagerProfile { get; set; }

    public virtual LocationOwnerProfile? LocationOwnerProfile { get; set; }

    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ProductionCompanyProfile? ProductionCompanyProfile { get; set; }

    public virtual ServiceProviderProfile? ServiceProviderProfile { get; set; }

    public virtual ICollection<ServiceProviderRequest> ServiceProviderRequests { get; set; } = new List<ServiceProviderRequest>();

    public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

    public virtual ICollection<VerificationRequest> VerificationRequests { get; set; } = new List<VerificationRequest>();

    public virtual ICollection<VisitRequest> VisitRequestRecipientUsers { get; set; } = new List<VisitRequest>();

    public virtual ICollection<VisitRequest> VisitRequestRequestedByUsers { get; set; } = new List<VisitRequest>();
}

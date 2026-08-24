using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ProductionCompanyProfile
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string ProductionCompanyName { get; set; } = null!;

    public long CountryId { get; set; }

    public long CityId { get; set; }

    public string? ProductionCompanyDescription { get; set; }

    public string? Website { get; set; }

    public string? Logo { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<BookingRequest> BookingRequests { get; set; } = new List<BookingRequest>();

    public virtual City City { get; set; } = null!;

    public virtual Country Country { get; set; } = null!;

    public virtual ICollection<ProjectLocationManagerAssignment> ProjectLocationManagerAssignments { get; set; } = new List<ProjectLocationManagerAssignment>();

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

    public virtual User User { get; set; } = null!;

    public virtual ICollection<VisitRequest> VisitRequests { get; set; } = new List<VisitRequest>();

    public virtual ICollection<ProductionCompanyProductionType> ProductionCompanyProductionTypes { get; set; } = new List<ProductionCompanyProductionType>();
}

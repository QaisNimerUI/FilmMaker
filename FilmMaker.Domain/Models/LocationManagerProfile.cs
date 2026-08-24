using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class LocationManagerProfile
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Iban { get; set; }

    public int? YearsOfExperience { get; set; }

    public decimal? CommissionPercentage { get; set; }

    public string? Bio { get; set; }

    public decimal? Rating { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Itinerary> Itineraries { get; set; } = new List<Itinerary>();

    public virtual ICollection<LocationManagementAssignment> LocationManagementAssignments { get; set; } = new List<LocationManagementAssignment>();

    public virtual ICollection<LocationManagerCity> LocationManagerCities { get; set; } = new List<LocationManagerCity>();

    public virtual ICollection<LocationManagerProject> LocationManagerProjects { get; set; } = new List<LocationManagerProject>();

    public virtual ICollection<ProjectLocationManagerAssignment> ProjectLocationManagerAssignments { get; set; } = new List<ProjectLocationManagerAssignment>();

    public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

    public virtual User User { get; set; } = null!;
}

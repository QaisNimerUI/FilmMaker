using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ProjectType
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    //public virtual ICollection<ProductionCompanyProfile> ProductionCompanyProfiles { get; set; } = new List<ProductionCompanyProfile>();

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual ICollection<ProductionCompanyProductionType> ProductionCompanyProductionTypes { get; set; } = new List<ProductionCompanyProductionType>();
}

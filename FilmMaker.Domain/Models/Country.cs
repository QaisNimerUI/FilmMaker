using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class Country
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<City> Cities { get; set; } = new List<City>();

    public virtual ICollection<ProductionCompanyProfile> ProductionCompanyProfiles { get; set; } = new List<ProductionCompanyProfile>();
}

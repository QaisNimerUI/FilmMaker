using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class City
{
    public long Id { get; set; }

    public long CountryId { get; set; }

    public string Name { get; set; } = null!;

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual Country Country { get; set; } = null!;

    public virtual ICollection<LocationManagerCity> LocationManagerCities { get; set; } = new List<LocationManagerCity>();

    public virtual ICollection<Location> Locations { get; set; } = new List<Location>();

    public virtual ICollection<ProductionCompanyProfile> ProductionCompanyProfiles { get; set; } = new List<ProductionCompanyProfile>();

    public virtual ICollection<ServiceProviderCity> ServiceProviderCities { get; set; } = new List<ServiceProviderCity>();
}

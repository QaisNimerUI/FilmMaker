using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ServiceProviderCity
{
    public long Id { get; set; }

    public long ServiceProviderId { get; set; }

    public long CityId { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual City City { get; set; } = null!;

    public virtual ServiceProviderProfile ServiceProvider { get; set; } = null!;
}

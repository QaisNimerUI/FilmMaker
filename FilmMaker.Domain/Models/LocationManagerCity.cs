using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class LocationManagerCity
{
    public long Id { get; set; }

    public long LocationManagerId { get; set; }

    public long CityId { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual City City { get; set; } = null!;

    public virtual LocationManagerProfile LocationManager { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class LocationMedium
{
    public long Id { get; set; }

    public long LocationId { get; set; }

    public string FileUrl { get; set; } = null!;

    public string MediaType { get; set; } = null!;

    public int DisplayOrder { get; set; }

    public bool IsPrimary { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual Location Location { get; set; } = null!;
}

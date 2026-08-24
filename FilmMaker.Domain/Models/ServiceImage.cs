using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class ServiceImage
{
    public long Id { get; set; }

    public long ServiceId { get; set; }

    public string ImageUrl { get; set; } = null!;

    public int DisplayOrder { get; set; }

    public bool IsPrimary { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual Service Service { get; set; } = null!;
}

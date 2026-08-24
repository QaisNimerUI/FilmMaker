using System;
using System.Collections.Generic;

namespace FilmMaker.Domain.Models;

public partial class LocationManagerProject
{
    public long Id { get; set; }

    public long LocationManagerId { get; set; }

    public string ProjectName { get; set; } = null!;

    public string ProjectType { get; set; } = null!;

    public string? Description { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual LocationManagerProfile LocationManager { get; set; } = null!;
}

using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ProjectLocationManagerAssignmentConfiguration : IEntityTypeConfiguration<ProjectLocationManagerAssignment>
{
    public void Configure(EntityTypeBuilder<ProjectLocationManagerAssignment> builder)
    {
        builder.ToTable("ProjectLocationManagerAssignments", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.Status).HasMaxLength(30);

        builder.HasOne(d => d.AssignedByProductionCompany).WithMany(p => p.ProjectLocationManagerAssignments)
            .HasForeignKey(d => d.AssignedByProductionCompanyId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ProjectLocationManagerAssignments_ProductionCompanyProfiles");

        builder.HasOne(d => d.LocationManager).WithMany(p => p.ProjectLocationManagerAssignments)
            .HasForeignKey(d => d.LocationManagerId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ProjectLocationManagerAssignments_LocationManagerProfiles");

        builder.HasOne(d => d.Project).WithMany(p => p.ProjectLocationManagerAssignments)
            .HasForeignKey(d => d.ProjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ProjectLocationManagerAssignments_Projects");

    }
}
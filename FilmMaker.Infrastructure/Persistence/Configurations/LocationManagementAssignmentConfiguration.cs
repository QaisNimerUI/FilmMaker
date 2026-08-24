using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class LocationManagementAssignmentConfiguration : IEntityTypeConfiguration<LocationManagementAssignment>
{
    public void Configure(EntityTypeBuilder<LocationManagementAssignment> builder)
    {
        builder.ToTable("LocationManagementAssignments", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.Status).HasMaxLength(30);

        builder.HasOne(d => d.ApprovedByOwner).WithMany(p => p.LocationManagementAssignments)
            .HasForeignKey(d => d.ApprovedByOwnerId)
            .HasConstraintName("FK_LocationManagementAssignments_LocationOwners");

        builder.HasOne(d => d.Location).WithMany(p => p.LocationManagementAssignments)
            .HasForeignKey(d => d.LocationId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_LocationManagementAssignments_Locations");

        builder.HasOne(d => d.LocationManager).WithMany(p => p.LocationManagementAssignments)
            .HasForeignKey(d => d.LocationManagerId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_LocationManagementAssignments_LocationManagers");

    }
}
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class LocationManagerProjectConfiguration : IEntityTypeConfiguration<LocationManagerProject>
{
    public void Configure(EntityTypeBuilder<LocationManagerProject> builder)
    {
        builder.ToTable("LocationManagerProjects", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.ProjectName).HasMaxLength(200);
        builder.Property(e => e.ProjectType).HasMaxLength(100);

        builder.HasOne(d => d.LocationManager).WithMany(p => p.LocationManagerProjects)
            .HasForeignKey(d => d.LocationManagerId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_LocationManagerProjects_LocationManagerProfiles");

    }
}
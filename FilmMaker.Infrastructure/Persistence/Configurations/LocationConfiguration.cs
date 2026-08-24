using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("Locations", "FilmMaker");

        builder.Property(e => e.Address).HasMaxLength(500);
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.DailyPrice).HasColumnType("decimal(18, 2)");
        builder.Property(e => e.HourlyPrice).HasColumnType("decimal(18, 2)");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.Latitude).HasColumnType("decimal(9, 6)");
        builder.Property(e => e.Longitude).HasColumnType("decimal(9, 6)");
        builder.Property(e => e.Name).HasMaxLength(200);

        builder.HasOne(d => d.City).WithMany(p => p.Locations)
            .HasForeignKey(d => d.CityId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Locations_Cities");

        builder.HasOne(d => d.LocationOwner).WithMany(p => p.Locations)
            .HasForeignKey(d => d.LocationOwnerId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Locations_LocationOwnerProfiles");

        builder.HasOne(d => d.LocationType).WithMany(p => p.Locations)
            .HasForeignKey(d => d.LocationTypeId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Locations_LocationTypes");

    }
}
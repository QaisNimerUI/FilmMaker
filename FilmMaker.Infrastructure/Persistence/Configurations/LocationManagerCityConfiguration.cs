using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class LocationManagerCityConfiguration : IEntityTypeConfiguration<LocationManagerCity>
{
    public void Configure(EntityTypeBuilder<LocationManagerCity> builder)
    {
        builder.ToTable("LocationManagerCities", "FilmMaker");

        builder.HasIndex(e => new { e.LocationManagerId, e.CityId }, "UQ_LocationManagerCities").IsUnique();

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);

        builder.HasOne(d => d.City).WithMany(p => p.LocationManagerCities)
            .HasForeignKey(d => d.CityId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_LocationManagerCities_Cities");

        builder.HasOne(d => d.LocationManager).WithMany(p => p.LocationManagerCities)
            .HasForeignKey(d => d.LocationManagerId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_LocationManagerCities_LocationManagerProfiles");

    }
}
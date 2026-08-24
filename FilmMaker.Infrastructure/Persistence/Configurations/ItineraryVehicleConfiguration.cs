using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ItineraryVehicleConfiguration : IEntityTypeConfiguration<ItineraryVehicle>
{
    public void Configure(EntityTypeBuilder<ItineraryVehicle> builder)
    {
        builder.ToTable("ItineraryVehicles", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.PlateNumber).HasMaxLength(50);
        builder.Property(e => e.VehicleType).HasMaxLength(100);

        builder.HasOne(d => d.Driver).WithMany(p => p.ItineraryVehicles)
            .HasForeignKey(d => d.DriverId)
            .HasConstraintName("FK_ItineraryVehicles_ItineraryDrivers");

        builder.HasOne(d => d.Itinerary).WithMany(p => p.ItineraryVehicles)
            .HasForeignKey(d => d.ItineraryId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ItineraryVehicles_Itineraries");

    }
}
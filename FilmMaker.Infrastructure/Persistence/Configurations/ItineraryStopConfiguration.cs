using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ItineraryStopConfiguration : IEntityTypeConfiguration<ItineraryStop>
{
    public void Configure(EntityTypeBuilder<ItineraryStop> builder)
    {
        builder.ToTable("ItineraryStops", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.ExternalLocationName).HasMaxLength(200);
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.Latitude).HasColumnType("decimal(9, 6)");
        builder.Property(e => e.Longitude).HasColumnType("decimal(9, 6)");

        builder.HasOne(d => d.Itinerary).WithMany(p => p.ItineraryStops)
            .HasForeignKey(d => d.ItineraryId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ItineraryStops_Itineraries");

        builder.HasOne(d => d.Location).WithMany(p => p.ItineraryStops)
            .HasForeignKey(d => d.LocationId)
            .HasConstraintName("FK_ItineraryStops_Locations");

    }
}
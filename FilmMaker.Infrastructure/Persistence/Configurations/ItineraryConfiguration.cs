using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ItineraryConfiguration : IEntityTypeConfiguration<Itinerary>
{
    public void Configure(EntityTypeBuilder<Itinerary> builder)
    {
        builder.ToTable("Itineraries", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.Title).HasMaxLength(200);

        builder.HasOne(d => d.LocationManager).WithMany(p => p.Itineraries)
            .HasForeignKey(d => d.LocationManagerId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Itineraries_LocationManagerProfiles");

        builder.HasOne(d => d.Project).WithMany(p => p.Itineraries)
            .HasForeignKey(d => d.ProjectId)
            .HasConstraintName("FK_Itineraries_Projects");

    }
}
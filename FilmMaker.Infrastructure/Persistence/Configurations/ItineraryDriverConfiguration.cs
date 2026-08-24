using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ItineraryDriverConfiguration : IEntityTypeConfiguration<ItineraryDriver>
{
    public void Configure(EntityTypeBuilder<ItineraryDriver> builder)
    {
        builder.ToTable("ItineraryDrivers", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.FullName).HasMaxLength(200);
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.LicenseNumber).HasMaxLength(100);
        builder.Property(e => e.PhoneNumber).HasMaxLength(30);

        builder.HasOne(d => d.Itinerary).WithMany(p => p.ItineraryDrivers)
            .HasForeignKey(d => d.ItineraryId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ItineraryDrivers_Itineraries");

    }
}
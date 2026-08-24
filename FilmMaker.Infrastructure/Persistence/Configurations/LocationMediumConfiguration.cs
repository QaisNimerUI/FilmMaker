using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class LocationMediumConfiguration : IEntityTypeConfiguration<LocationMedium>
{
    public void Configure(EntityTypeBuilder<LocationMedium> builder)
    {
        builder.ToTable("LocationMedia", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.FileUrl).HasMaxLength(500);
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.MediaType).HasMaxLength(20);

        builder.HasOne(d => d.Location).WithMany(p => p.LocationMedia)
            .HasForeignKey(d => d.LocationId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_LocationMedia_Locations");

    }
}
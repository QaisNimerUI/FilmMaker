using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class LocationManagerProfileConfiguration : IEntityTypeConfiguration<LocationManagerProfile>
{
    public void Configure(EntityTypeBuilder<LocationManagerProfile> builder)
    {
        builder.ToTable("LocationManagerProfiles", "FilmMaker");

        builder.HasIndex(e => e.UserId, "UQ_LocationManagerProfiles_UserId").IsUnique();

        builder.Property(e => e.CommissionPercentage).HasColumnType("decimal(5, 2)");
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.FullName).HasMaxLength(200);
        builder.Property(e => e.Iban)
            .HasMaxLength(100)
            .HasColumnName("IBAN");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.Rating).HasColumnType("decimal(3, 2)");

        builder.HasOne(d => d.User).WithOne(p => p.LocationManagerProfile)
            .HasForeignKey<LocationManagerProfile>(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_LocationManagerProfiles_Users");

    }
}
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class LocationOwnerProfileConfiguration : IEntityTypeConfiguration<LocationOwnerProfile>
{
    public void Configure(EntityTypeBuilder<LocationOwnerProfile> builder)
    {
        builder.ToTable("LocationOwnerProfiles", "FilmMaker");

        builder.HasIndex(e => e.UserId, "UQ_LocationOwnerProfiles_UserId").IsUnique();

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.FullName).HasMaxLength(200);
        builder.Property(e => e.Iban)
            .HasMaxLength(100)
            .HasColumnName("IBAN");
        builder.Property(e => e.IsActive).HasDefaultValue(true);

        builder.HasOne(d => d.User).WithOne(p => p.LocationOwnerProfile)
            .HasForeignKey<LocationOwnerProfile>(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_LocationOwnerProfiles_Users");

    }
}
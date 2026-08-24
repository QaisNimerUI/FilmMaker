using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ServiceProviderProfileConfiguration : IEntityTypeConfiguration<ServiceProviderProfile>
{
    public void Configure(EntityTypeBuilder<ServiceProviderProfile> builder)
    {
        builder.ToTable("ServiceProviderProfiles", "FilmMaker");

        builder.HasIndex(e => e.UserId, "UQ_ServiceProviderProfiles_UserId").IsUnique();

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.FullName).HasMaxLength(200);
        builder.Property(e => e.Iban)
            .HasMaxLength(100)
            .HasColumnName("IBAN");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.ProfileImage).HasMaxLength(500);
        builder.Property(e => e.StartingPrice).HasColumnType("decimal(18, 2)");

        builder.HasOne(d => d.ServiceType).WithMany(p => p.ServiceProviderProfiles)
            .HasForeignKey(d => d.ServiceTypeId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceProviderProfiles_ServiceTypes");

        builder.HasOne(d => d.User).WithOne(p => p.ServiceProviderProfile)
            .HasForeignKey<ServiceProviderProfile>(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceProviderProfiles_Users");

    }
}
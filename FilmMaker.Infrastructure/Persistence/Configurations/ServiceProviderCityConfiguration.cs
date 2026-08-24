using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ServiceProviderCityConfiguration : IEntityTypeConfiguration<ServiceProviderCity>
{
    public void Configure(EntityTypeBuilder<ServiceProviderCity> builder)
    {
        builder.ToTable("ServiceProviderCities", "FilmMaker");

        builder.HasIndex(e => new { e.ServiceProviderId, e.CityId }, "UQ_ServiceProviderCities").IsUnique();

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);

        builder.HasOne(d => d.City).WithMany(p => p.ServiceProviderCities)
            .HasForeignKey(d => d.CityId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceProviderCities_Cities");

        builder.HasOne(d => d.ServiceProvider).WithMany(p => p.ServiceProviderCities)
            .HasForeignKey(d => d.ServiceProviderId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceProviderCities_ServiceProviderProfiles");

    }
}
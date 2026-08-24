using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ServiceProviderRequestConfiguration : IEntityTypeConfiguration<ServiceProviderRequest>
{
    public void Configure(EntityTypeBuilder<ServiceProviderRequest> builder)
    {
        builder.ToTable("ServiceProviderRequests", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.SentByRole).HasMaxLength(50);
        builder.Property(e => e.Status).HasMaxLength(30);

        builder.HasOne(d => d.SentByUser).WithMany(p => p.ServiceProviderRequests)
            .HasForeignKey(d => d.SentByUserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceProviderRequests_Users");

        builder.HasOne(d => d.Service).WithMany(p => p.ServiceProviderRequests)
            .HasForeignKey(d => d.ServiceId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceProviderRequests_Services");

        builder.HasOne(d => d.ServiceProvider).WithMany(p => p.ServiceProviderRequests)
            .HasForeignKey(d => d.ServiceProviderId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceProviderRequests_ServiceProviderProfiles");

        builder.HasOne(d => d.ServiceRequest).WithMany(p => p.ServiceProviderRequests)
            .HasForeignKey(d => d.ServiceRequestId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceProviderRequests_ServiceRequests");

    }
}
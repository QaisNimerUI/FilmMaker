using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ServiceBookingConfiguration : IEntityTypeConfiguration<ServiceBooking>
{
    public void Configure(EntityTypeBuilder<ServiceBooking> builder)
    {
        builder.ToTable("ServiceBookings", "FilmMaker");

        builder.Property(e => e.AgreedPrice).HasColumnType("decimal(18, 2)");
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.Status).HasMaxLength(30);

        builder.HasOne(d => d.Location).WithMany(p => p.ServiceBookings)
            .HasForeignKey(d => d.LocationId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceBookings_Locations");

        builder.HasOne(d => d.Project).WithMany(p => p.ServiceBookings)
            .HasForeignKey(d => d.ProjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceBookings_Projects");

        builder.HasOne(d => d.Service).WithMany(p => p.ServiceBookings)
            .HasForeignKey(d => d.ServiceId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceBookings_Services");

        builder.HasOne(d => d.ServiceProvider).WithMany(p => p.ServiceBookings)
            .HasForeignKey(d => d.ServiceProviderId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceBookings_ServiceProviderProfiles");

        builder.HasOne(d => d.ServiceRequest).WithMany(p => p.ServiceBookings)
            .HasForeignKey(d => d.ServiceRequestId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceBookings_ServiceRequests");

    }
}
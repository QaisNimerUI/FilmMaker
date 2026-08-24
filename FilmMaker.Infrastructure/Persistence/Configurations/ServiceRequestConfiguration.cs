using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ServiceRequestConfiguration : IEntityTypeConfiguration<ServiceRequest>
{
    public void Configure(EntityTypeBuilder<ServiceRequest> builder)
    {
        builder.ToTable("ServiceRequests", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);

        builder.HasOne(d => d.AssignedLocationManager).WithMany(p => p.ServiceRequests)
            .HasForeignKey(d => d.AssignedLocationManagerId)
            .HasConstraintName("FK_ServiceRequests_LocationManagerProfiles");

        builder.HasOne(d => d.Location).WithMany(p => p.ServiceRequests)
            .HasForeignKey(d => d.LocationId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceRequests_Locations");

        builder.HasOne(d => d.ProductionCompany).WithMany(p => p.ServiceRequests)
            .HasForeignKey(d => d.ProductionCompanyId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceRequests_ProductionCompanyProfiles");

        builder.HasOne(d => d.ProjectAssignment).WithMany(p => p.ServiceRequests)
            .HasForeignKey(d => d.ProjectAssignmentId)
            .HasConstraintName("FK_ServiceRequests_ProjectAssignments");

        builder.HasOne(d => d.Project).WithMany(p => p.ServiceRequests)
            .HasForeignKey(d => d.ProjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceRequests_Projects");

        builder.HasOne(d => d.RequestedByUser).WithMany(p => p.ServiceRequests)
            .HasForeignKey(d => d.RequestedByUserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceRequests_Users");

        builder.HasOne(d => d.ServiceType).WithMany(p => p.ServiceRequests)
            .HasForeignKey(d => d.ServiceTypeId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ServiceRequests_ServiceTypes");

    }
}
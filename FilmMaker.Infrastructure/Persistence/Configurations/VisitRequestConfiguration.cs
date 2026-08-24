using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class VisitRequestConfiguration : IEntityTypeConfiguration<VisitRequest>
{
    public void Configure(EntityTypeBuilder<VisitRequest> builder)
    {
        builder.ToTable("VisitRequests", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.Status).HasMaxLength(30);

        builder.HasOne(d => d.Location).WithMany(p => p.VisitRequests)
            .HasForeignKey(d => d.LocationId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_VisitRequests_Locations");

        builder.HasOne(d => d.ProductionCompany).WithMany(p => p.VisitRequests)
            .HasForeignKey(d => d.ProductionCompanyId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_VisitRequests_ProductionCompanies");

        builder.HasOne(d => d.ProjectAssignment).WithMany(p => p.VisitRequests)
            .HasForeignKey(d => d.ProjectAssignmentId)
            .HasConstraintName("FK_VisitRequests_ProjectAssignments");

        builder.HasOne(d => d.Project).WithMany(p => p.VisitRequests)
            .HasForeignKey(d => d.ProjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_VisitRequests_Projects");

        builder.HasOne(d => d.RecipientUser).WithMany(p => p.VisitRequestRecipientUsers)
            .HasForeignKey(d => d.RecipientUserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_VisitRequests_Users_Recipient");

        builder.HasOne(d => d.RequestedByUser).WithMany(p => p.VisitRequestRequestedByUsers)
            .HasForeignKey(d => d.RequestedByUserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_VisitRequests_Users_RequestedBy");

    }
}
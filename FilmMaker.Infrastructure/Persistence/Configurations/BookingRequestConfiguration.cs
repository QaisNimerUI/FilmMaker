using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class BookingRequestConfiguration : IEntityTypeConfiguration<BookingRequest>
{
    public void Configure(EntityTypeBuilder<BookingRequest> builder)
    {
        builder.ToTable("BookingRequests", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.Status).HasMaxLength(30);

        builder.HasOne(d => d.Location).WithMany(p => p.BookingRequests)
            .HasForeignKey(d => d.LocationId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_BookingRequests_Locations");

        builder.HasOne(d => d.ProductionCompany).WithMany(p => p.BookingRequests)
            .HasForeignKey(d => d.ProductionCompanyId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_BookingRequests_ProductionCompanies");

        builder.HasOne(d => d.ProjectAssignment).WithMany(p => p.BookingRequests)
            .HasForeignKey(d => d.ProjectAssignmentId)
            .HasConstraintName("FK_BookingRequests_ProjectAssignments");

        builder.HasOne(d => d.Project).WithMany(p => p.BookingRequests)
            .HasForeignKey(d => d.ProjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_BookingRequests_Projects");

        builder.HasOne(d => d.RecipientUser).WithMany(p => p.BookingRequestRecipientUsers)
            .HasForeignKey(d => d.RecipientUserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_BookingRequests_Users_Recipient");

        builder.HasOne(d => d.RequestedByUser).WithMany(p => p.BookingRequestRequestedByUsers)
            .HasForeignKey(d => d.RequestedByUserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_BookingRequests_Users_RequestedBy");

    }
}
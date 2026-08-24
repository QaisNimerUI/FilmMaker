using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class CancellationRequestConfiguration : IEntityTypeConfiguration<CancellationRequest>
{
    public void Configure(EntityTypeBuilder<CancellationRequest> builder)
    {
        builder.ToTable("CancellationRequests", "FilmMaker");

        builder.Property(e => e.CancellationStatus).HasMaxLength(30);
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.DeductedAmount).HasColumnType("decimal(18, 2)");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.RefundAmount).HasColumnType("decimal(18, 2)");

        builder.HasOne(d => d.BookingRequest).WithMany(p => p.CancellationRequests)
            .HasForeignKey(d => d.BookingRequestId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_CancellationRequests_BookingRequests");

        builder.HasOne(d => d.RequestedByUser).WithMany(p => p.CancellationRequests)
            .HasForeignKey(d => d.RequestedByUserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_CancellationRequests_Users");

    }
}
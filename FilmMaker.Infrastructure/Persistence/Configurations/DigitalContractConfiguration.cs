using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class DigitalContractConfiguration : IEntityTypeConfiguration<DigitalContract>
{
    public void Configure(EntityTypeBuilder<DigitalContract> builder)
    {
        builder.ToTable("DigitalContracts", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);

        builder.HasOne(d => d.BookingRequest).WithMany(p => p.DigitalContracts)
            .HasForeignKey(d => d.BookingRequestId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_DigitalContracts_BookingRequests");

    }
}
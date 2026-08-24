using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class EscrowTransactionConfiguration : IEntityTypeConfiguration<EscrowTransaction>
{
    public void Configure(EntityTypeBuilder<EscrowTransaction> builder)
    {
        builder.ToTable("EscrowTransactions", "FilmMaker");

        builder.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.Status).HasMaxLength(30);

        builder.HasOne(d => d.Payment).WithMany(p => p.EscrowTransactions)
            .HasForeignKey(d => d.PaymentId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_EscrowTransactions_Payments");

        builder.HasOne(d => d.RecipientUser).WithMany(p => p.EscrowTransactions)
            .HasForeignKey(d => d.RecipientUserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_EscrowTransactions_Users");

    }
}
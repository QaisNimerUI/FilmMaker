using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ContractApprovalConfiguration : IEntityTypeConfiguration<ContractApproval>
{
    public void Configure(EntityTypeBuilder<ContractApproval> builder)
    {
        builder.ToTable("ContractApprovals", "FilmMaker");

        builder.Property(e => e.ApprovalStatus).HasMaxLength(30);
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.PartyRole).HasMaxLength(50);

        builder.HasOne(d => d.Contract).WithMany(p => p.ContractApprovals)
            .HasForeignKey(d => d.ContractId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ContractApprovals_DigitalContracts");

        builder.HasOne(d => d.User).WithMany(p => p.ContractApprovals)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ContractApprovals_Users");

    }
}
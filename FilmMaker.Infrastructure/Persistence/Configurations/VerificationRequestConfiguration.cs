using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class VerificationRequestConfiguration : IEntityTypeConfiguration<VerificationRequest>
{
    public void Configure(EntityTypeBuilder<VerificationRequest> builder)
    {
        builder.ToTable("VerificationRequests", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IbanDocumentUrl).HasMaxLength(500);
        builder.Property(e => e.IdentityDocumentUrl).HasMaxLength(500);
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.Status)
            .HasMaxLength(30)
            .HasDefaultValue("Pending");
        builder.Property(e => e.SubmittedAt).HasDefaultValueSql("(getdate())");

        builder.HasOne(d => d.ReviewedByAdmin).WithMany(p => p.VerificationRequests)
            .HasPrincipalKey(p => p.UserId)
            .HasForeignKey(d => d.ReviewedByAdminId)
            .HasConstraintName("FK_VerificationRequests_AdminProfiles");

        builder.HasOne(d => d.User).WithMany(p => p.VerificationRequests)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_VerificationRequests_Users");

    }
}
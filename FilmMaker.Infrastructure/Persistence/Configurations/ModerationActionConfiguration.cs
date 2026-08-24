using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ModerationActionConfiguration : IEntityTypeConfiguration<ModerationAction>
{
    public void Configure(EntityTypeBuilder<ModerationAction> builder)
    {
        builder.ToTable("ModerationActions", "FilmMaker");

        builder.Property(e => e.ActionType).HasMaxLength(50);
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.TargetEntityType).HasMaxLength(100);

        builder.HasOne(d => d.Admin).WithMany(p => p.ModerationActions)
            .HasForeignKey(d => d.AdminId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ModerationActions_AdminProfiles");

    }
}
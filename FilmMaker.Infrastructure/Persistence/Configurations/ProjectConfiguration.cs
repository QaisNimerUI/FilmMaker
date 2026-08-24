using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.ProjectName).HasMaxLength(200);
        builder.Property(e => e.Status).HasMaxLength(30);

        builder.HasOne(d => d.ProductionCompany).WithMany(p => p.Projects)
            .HasForeignKey(d => d.ProductionCompanyId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Projects_ProductionCompanyProfiles");

        builder.HasOne(d => d.ProjectType).WithMany(p => p.Projects)
            .HasForeignKey(d => d.ProjectTypeId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Projects_ProjectTypes");

    }
}
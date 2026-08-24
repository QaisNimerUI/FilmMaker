using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ProductionCompanyProfileConfiguration : IEntityTypeConfiguration<ProductionCompanyProfile>
{
    public void Configure(EntityTypeBuilder<ProductionCompanyProfile> builder)
    {
        builder.ToTable("ProductionCompanyProfiles", "FilmMaker");

        builder.HasIndex(e => e.UserId, "UQ_ProductionCompanyProfiles_UserId").IsUnique();

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.Logo).HasMaxLength(500);
        builder.Property(e => e.ProductionCompanyName).HasMaxLength(200);
        builder.Property(e => e.Website).HasMaxLength(500);

        builder.HasOne(d => d.City).WithMany(p => p.ProductionCompanyProfiles)
            .HasForeignKey(d => d.CityId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ProductionCompanyProfiles_Cities");

        builder.HasOne(d => d.Country).WithMany(p => p.ProductionCompanyProfiles)
            .HasForeignKey(d => d.CountryId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ProductionCompanyProfiles_Countries");

        builder.HasOne(d => d.User).WithOne(p => p.ProductionCompanyProfile)
            .HasForeignKey<ProductionCompanyProfile>(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ProductionCompanyProfiles_Users");

    }
}
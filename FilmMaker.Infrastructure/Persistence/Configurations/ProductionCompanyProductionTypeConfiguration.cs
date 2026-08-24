using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilmMaker.Infrastructure.Persistence.Configurations
{
    public class ProductionCompanyProductionTypeConfiguration : IEntityTypeConfiguration<ProductionCompanyProductionType>
    {
        public void Configure(
            EntityTypeBuilder<ProductionCompanyProductionType> entity)
        {
            entity.HasKey(e => e.Id)
                .HasName("PK_ProductionCompanyProductionTypes");

            entity.ToTable(
                "ProductionCompanyProductionTypes",
                "FilmMaker");

            entity.HasIndex(
                    e => new
                    {
                        e.ProductionCompanyId,
                        e.ProjectTypeId
                    },
                    "UQ_ProductionCompanyProductionTypes")
                .IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.HasOne(e => e.ProductionCompany)
                .WithMany(e => e.ProductionCompanyProductionTypes)
                .HasForeignKey(e => e.ProductionCompanyId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName(
                    "FK_ProductionCompanyProductionTypes_ProductionCompanyProfiles");

            entity.HasOne(e => e.ProjectType)
                .WithMany(e => e.ProductionCompanyProductionTypes)
                .HasForeignKey(e => e.ProjectTypeId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName(
                    "FK_ProductionCompanyProductionTypes_ProjectTypes");
        }
    }
}

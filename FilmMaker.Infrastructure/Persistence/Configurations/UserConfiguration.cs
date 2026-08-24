using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users", "FilmMaker");

        builder.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.Email).HasMaxLength(320);
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.Password).HasMaxLength(500);
        builder.Property(e => e.PhoneNumber).HasMaxLength(30);
        builder.Property(e => e.Role).HasMaxLength(50);

    }
}
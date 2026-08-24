using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ItineraryCrewMemberConfiguration : IEntityTypeConfiguration<ItineraryCrewMember>
{
    public void Configure(EntityTypeBuilder<ItineraryCrewMember> builder)
    {
        builder.ToTable("ItineraryCrewMembers", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.FullName).HasMaxLength(200);
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.PhoneNumber).HasMaxLength(30);

        builder.HasOne(d => d.Itinerary).WithMany(p => p.ItineraryCrewMembers)
            .HasForeignKey(d => d.ItineraryId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ItineraryCrewMembers_Itineraries");

        builder.HasOne(d => d.JobTitle).WithMany(p => p.ItineraryCrewMembers)
            .HasForeignKey(d => d.JobTitleId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ItineraryCrewMembers_JobTitles");

    }
}
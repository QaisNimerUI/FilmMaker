using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class ConversationParticipantConfiguration : IEntityTypeConfiguration<ConversationParticipant>
{
    public void Configure(EntityTypeBuilder<ConversationParticipant> builder)
    {
        builder.ToTable("ConversationParticipants", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);

        builder.HasOne(d => d.Conversation).WithMany(p => p.ConversationParticipants)
            .HasForeignKey(d => d.ConversationId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ConversationParticipants_Conversations");

        builder.HasOne(d => d.User).WithMany(p => p.ConversationParticipants)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ConversationParticipants_Users");

    }
}
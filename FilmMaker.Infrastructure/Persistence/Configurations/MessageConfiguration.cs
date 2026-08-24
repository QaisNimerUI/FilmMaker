using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmMaker.Infrastructure.Persistence.Configurations;

public sealed class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("Messages", "FilmMaker");

        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);

        builder.HasOne(d => d.Conversation).WithMany(p => p.Messages)
            .HasForeignKey(d => d.ConversationId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Messages_Conversations");

        builder.HasOne(d => d.SenderUser).WithMany(p => p.Messages)
            .HasForeignKey(d => d.SenderUserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Messages_Users");

    }
}
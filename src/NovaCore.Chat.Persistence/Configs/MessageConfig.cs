namespace NovaCore.Chat.Persistence.Configs;

public sealed class MessageConfig : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("messages");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.SenderType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Format)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.ReferenceType)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder
            .Property(x => x.ClientMessageId)
            .HasMaxLength(Message.MaxClientMessageIdLength);

        builder
            .Property(x => x.Content)
            .HasMaxLength(Message.MaxContentLength);

        builder
            .HasMany(x => x.Attachments)
            .WithOne()
            .HasForeignKey(x => x.MessageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Mentions)
            .WithOne()
            .HasForeignKey(x => x.MessageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Reactions)
            .WithOne()
            .HasForeignKey(x => x.MessageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne<Conversation>()
            .WithMany()
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => new { x.ConversationId, x.Sequence })
            .IsUnique();
        builder
            .HasIndex(x => new
            {
                x.ConversationId,
                x.SenderId,
                x.ClientMessageId,
            })
            .IsUnique();
        builder.HasIndex(x => new { x.ConversationId, x.UpdatedAt });

        builder.ConfigureCommonFields();
    }
}

namespace NovaCore.Chat.Persistence.Configs;

public sealed class PinnedMessageConfig : IEntityTypeConfiguration<PinnedMessage>
{
    public void Configure(EntityTypeBuilder<PinnedMessage> builder)
    {
        builder.ToTable("pinned_messages");

        builder.HasKey(x => new { x.ConversationId, x.MessageId });

        builder
            .HasOne<Message>()
            .WithMany()
            .HasForeignKey(x => x.MessageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ConfigureCommonFields();
    }
}

namespace NovaCore.Chat.Persistence.Configs;

public sealed class MessageReactionConfig : IEntityTypeConfiguration<MessageReaction>
{
    public void Configure(EntityTypeBuilder<MessageReaction> builder)
    {
        builder.ToTable("message_reactions");

        builder.HasKey(x => new { x.MessageId, x.ParticipantId });

        builder
            .Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.ConfigureCommonFields();
    }
}

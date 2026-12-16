namespace NovaCore.Chat.Persistence.Configs;

public sealed class MessageMentionConfig : IEntityTypeConfiguration<MessageMention>
{
    public void Configure(EntityTypeBuilder<MessageMention> builder)
    {
        builder.ToTable("message_mentions");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder.HasIndex(x => x.MessageId);
        builder.HasIndex(x => x.ParticipantId);

        builder.ConfigureCommonFields();
    }
}

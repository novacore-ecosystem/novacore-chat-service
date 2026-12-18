namespace NovaCore.Chat.Persistence.Configs;

public sealed class ConversationParticipantConfig : IEntityTypeConfiguration<ConversationParticipant>
{
    public void Configure(EntityTypeBuilder<ConversationParticipant> builder)
    {
        builder.ToTable("conversation_participants");

        builder.HasKey(x => new { x.ConversationId, x.ParticipantId });

        builder
            .Property(x => x.Kind)
            .IsRequired();

        builder
            .Property(x => x.Role)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .IsRequired();

        builder
            .Property(x => x.NotificationMode)
            .IsRequired();

        builder.HasIndex(x => new { x.ParticipantId, x.Status });

        builder.ConfigureCommonFields();
    }
}

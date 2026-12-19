namespace NovaCore.Chat.Persistence.Configs;

public sealed class HiddenMessageConfig : IEntityTypeConfiguration<HiddenMessage>
{
    public void Configure(EntityTypeBuilder<HiddenMessage> builder)
    {
        builder.ToTable("hidden_messages");

        builder.HasKey(x => new { x.MessageId, x.ParticipantId });

        builder
            .HasOne<Message>()
            .WithMany()
            .HasForeignKey(x => x.MessageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.ParticipantId);

        builder.ConfigureCommonFields();
    }
}

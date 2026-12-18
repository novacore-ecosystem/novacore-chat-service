namespace NovaCore.Chat.Persistence.Configs;

public sealed class ConversationAssignmentConfig : IEntityTypeConfiguration<ConversationAssignment>
{
    public void Configure(EntityTypeBuilder<ConversationAssignment> builder)
    {
        builder.ToTable("conversation_assignments");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Action)
            .IsRequired();

        builder
            .Property(x => x.Outcome)
            .IsRequired();

        builder
            .Property(x => x.Reason)
            .HasMaxLength(ConversationTransfer.MaxReasonLength);

        builder.HasIndex(x => new { x.ConversationId, x.OccurredAt });

        builder.ConfigureCommonFields();
    }
}

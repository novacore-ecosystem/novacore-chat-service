namespace NovaCore.Chat.Persistence.Configs;

public sealed class ConversationTransferConfig : IEntityTypeConfiguration<ConversationTransfer>
{
    public void Configure(EntityTypeBuilder<ConversationTransfer> builder)
    {
        builder.ToTable("conversation_transfers");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Status)
            .IsRequired();

        builder
            .Property(x => x.Reason)
            .HasMaxLength(ConversationTransfer.MaxReasonLength);

        builder
            .HasIndex(x => x.ConversationId)
            .IsUnique()
            .HasFilter("status = 1");
        builder.HasIndex(x => new { x.ToUserId, x.Status });
        builder.HasIndex(x => new { x.Status, x.ExpiresAt });

        builder.ConfigureCommonFields();
    }
}

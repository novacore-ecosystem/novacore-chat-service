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
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Reason)
            .HasMaxLength(ConversationTransfer.MaxReasonLength);

        builder
            .HasIndex(x => x.ConversationId)
            .IsUnique()
            .HasFilter("status = 'Pending'");
        builder.HasIndex(x => new { x.ToUserId, x.Status });
        builder.HasIndex(x => new { x.Status, x.ExpiresAt });

        builder.ConfigureCommonFields();
    }
}

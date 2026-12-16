namespace NovaCore.Chat.Persistence.Configs;

public sealed class ConversationTagConfig : IEntityTypeConfiguration<ConversationTag>
{
    public void Configure(EntityTypeBuilder<ConversationTag> builder)
    {
        builder.ToTable("conversation_tags");

        builder.HasKey(x => new { x.ConversationId, x.TagId });

        builder
            .HasOne<Tag>()
            .WithMany()
            .HasForeignKey(x => x.TagId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.TagId);

        builder.ConfigureCommonFields();
    }
}

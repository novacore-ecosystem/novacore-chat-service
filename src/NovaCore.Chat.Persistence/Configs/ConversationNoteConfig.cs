namespace NovaCore.Chat.Persistence.Configs;

public sealed class ConversationNoteConfig : IEntityTypeConfiguration<ConversationNote>
{
    public void Configure(EntityTypeBuilder<ConversationNote> builder)
    {
        builder.ToTable("conversation_notes");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Content)
            .HasMaxLength(ConversationNote.MaxContentLength);

        builder
            .Property(x => x.AuthorName)
            .HasMaxLength(ConversationNote.MaxAuthorNameLength)
            .HasDefaultValue(string.Empty);

        builder.HasIndex(x => x.ConversationId);

        builder.ConfigureCommonFields();
    }
}

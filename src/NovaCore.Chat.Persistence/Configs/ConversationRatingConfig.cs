namespace NovaCore.Chat.Persistence.Configs;

public sealed class ConversationRatingConfig : IEntityTypeConfiguration<ConversationRating>
{
    public void Configure(EntityTypeBuilder<ConversationRating> builder)
    {
        builder.ToTable("conversation_ratings");

        builder.HasKey(x => x.ConversationId);

        builder
            .Property(x => x.Comment)
            .HasMaxLength(ConversationRating.MaxCommentLength);


        builder.ConfigureCommonFields();
    }
}

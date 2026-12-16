namespace NovaCore.Chat.Persistence.Configs;

public sealed class ConversationConfig : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("conversations");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Priority)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Title)
            .HasMaxLength(Conversation.MaxTitleLength);

        builder
            .Property(x => x.Description)
            .HasMaxLength(Conversation.MaxDescriptionLength);

        builder
            .Property(x => x.AvatarUrl)
            .HasMaxLength(Conversation.MaxAvatarUrlLength);

        builder
            .Property(x => x.DirectKey)
            .HasMaxLength(70);

        builder
            .Property(x => x.Reason)
            .HasMaxLength(Conversation.MaxReasonLength);

        builder
            .HasMany(x => x.Participants)
            .WithOne()
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Transfers)
            .WithOne()
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Assignments)
            .WithOne()
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Notes)
            .WithOne()
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Tags)
            .WithOne()
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Pins)
            .WithOne()
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(x => x.Rating)
            .WithOne()
            .HasForeignKey<ConversationRating>(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => x.DirectKey)
            .IsUnique();
        builder.HasIndex(x => new { x.Type, x.Status, x.QueueId });
        builder.HasIndex(x => x.AssigneeId);
        builder.HasIndex(x => x.ContactId);

        builder.ConfigureCommonFields();
    }
}

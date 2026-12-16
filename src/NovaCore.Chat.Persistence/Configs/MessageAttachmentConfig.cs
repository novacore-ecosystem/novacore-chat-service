namespace NovaCore.Chat.Persistence.Configs;

public sealed class MessageAttachmentConfig : IEntityTypeConfiguration<MessageAttachment>
{
    public void Configure(EntityTypeBuilder<MessageAttachment> builder)
    {
        builder.ToTable("message_attachments");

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
            .Property(x => x.FileName)
            .HasMaxLength(MessageAttachment.MaxFileNameLength);

        builder
            .Property(x => x.ContentType)
            .HasMaxLength(MessageAttachment.MaxContentTypeLength);

        builder
            .Property(x => x.Url)
            .HasMaxLength(MessageAttachment.MaxUrlLength);

        builder.HasIndex(x => x.MessageId);

        builder.ConfigureCommonFields();
    }
}

namespace NovaCore.Chat.Persistence.Configs;

public sealed class SupportQueueConfig : IEntityTypeConfiguration<SupportQueue>
{
    public void Configure(EntityTypeBuilder<SupportQueue> builder)
    {
        builder.ToTable("support_queues");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Code)
            .HasConversion(
                x => x.Value,
                x => QueueCode.Create(x))
            .HasMaxLength(QueueCode.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.Name)
            .HasMaxLength(SupportQueue.MaxNameLength);

        builder
            .Property(x => x.Description)
            .HasMaxLength(SupportQueue.MaxDescriptionLength);

        builder
            .HasIndex(x => x.Code)
            .IsUnique();
        builder
            .HasIndex(x => x.IsDefault)
            .IsUnique()
            .HasFilter("is_default");

        builder.ConfigureCommonFields();
    }
}

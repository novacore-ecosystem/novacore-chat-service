namespace NovaCore.Chat.Persistence.Configs;

public sealed class TagConfig : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.ToTable("tags");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Code)
            .HasConversion(
                x => x.Value,
                x => TagCode.Create(x))
            .HasMaxLength(TagCode.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.Name)
            .HasMaxLength(Tag.MaxNameLength);

        builder
            .Property(x => x.Color)
            .HasMaxLength(Tag.MaxColorLength);

        builder
            .HasIndex(x => x.Code)
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}

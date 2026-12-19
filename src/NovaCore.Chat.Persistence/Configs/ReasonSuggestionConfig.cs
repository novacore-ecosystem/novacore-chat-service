namespace NovaCore.Chat.Persistence.Configs;

public sealed class ReasonSuggestionConfig : IEntityTypeConfiguration<ReasonSuggestion>
{
    public void Configure(EntityTypeBuilder<ReasonSuggestion> builder)
    {
        builder.ToTable("reason_suggestions");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Code)
            .HasConversion(
                x => x.Value,
                x => ReasonCode.Create(x))
            .HasMaxLength(ReasonCode.MaxLength)
            .IsRequired();

        builder
            .HasMany(x => x.Texts)
            .WithOne()
            .HasForeignKey(x => x.ReasonSuggestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => x.Code)
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}

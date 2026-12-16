using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Chat.Persistence.Configs;

public sealed class ReasonSuggestionTextConfig : IEntityTypeConfiguration<ReasonSuggestionText>
{
    public void Configure(EntityTypeBuilder<ReasonSuggestionText> builder)
    {
        builder.ToTable("reason_suggestion_texts");

        builder.HasKey(x => new { x.ReasonSuggestionId, x.Language });

        builder
            .Property(x => x.Language)
            .HasConversion(
                x => x.Value,
                x => LanguageCode.Create(x))
            .HasMaxLength(10);

        builder
            .Property(x => x.Text)
            .HasMaxLength(ReasonSuggestionText.MaxLength);

        builder.ConfigureCommonFields();
    }
}

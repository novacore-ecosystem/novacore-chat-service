using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Persistence.Configs;

public sealed class ChannelAccountConfig : IEntityTypeConfiguration<ChannelAccount>
{
    public void Configure(EntityTypeBuilder<ChannelAccount> builder)
    {
        builder.ToTable("channel_accounts");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.ExternalId)
            .HasMaxLength(ChannelAccount.MaxValueLength);

        builder
            .Property(x => x.Name)
            .HasMaxLength(ChannelAccount.MaxNameLength);

        builder
            .Property(x => x.AppId)
            .HasMaxLength(ChannelAccount.MaxValueLength);

        builder
            .Property(x => x.SecretKey)
            .HasMaxLength(ChannelAccount.MaxSecretLength);

        builder
            .Property(x => x.AccessToken)
            .HasMaxLength(ChannelAccount.MaxSecretLength);

        builder
            .Property(x => x.RefreshToken)
            .HasMaxLength(ChannelAccount.MaxSecretLength);

        builder
            .HasIndex(x => new { x.Channel, x.ExternalId })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}

using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Chat.Persistence.Configs;

public sealed class ContactConfig : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.ToTable("contacts");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.DisplayName)
            .HasMaxLength(Contact.MaxNameLength);

        builder
            .Property(x => x.Email)
            .HasConversion(
                x => x!.Value,
                x => Email.Create(x))
            .HasMaxLength(100);

        builder
            .Property(x => x.Phone)
            .HasConversion(
                x => x!.Value,
                x => PhoneNumber.Create(x))
            .HasMaxLength(30);

        builder
            .HasIndex(x => x.UserId)
            .IsUnique();

        builder
            .Property(x => x.ExternalId)
            .HasMaxLength(Contact.MaxExternalIdLength);

        builder
            .HasIndex(x => new { x.ExternalChannel, x.ExternalId })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}

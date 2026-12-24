using NovaCore.Chat.Domain.Channels;

using NovaCore.BuildingBlock.Persistence.Ef.DbContext;

namespace NovaCore.Chat.Persistence.Engine;

public sealed class ChatDbContext(DbContextOptions<ChatDbContext> options)
    : DbContextBase(options)
{
    public DbSet<Conversation> Conversations { get; set; } = null!;
    public DbSet<Message> Messages { get; set; } = null!;
    public DbSet<HiddenMessage> HiddenMessages { get; set; } = null!;
    public DbSet<Contact> Contacts { get; set; } = null!;
    public DbSet<ChannelAccount> ChannelAccounts { get; set; } = null!;
    public DbSet<SupportQueue> SupportQueues { get; set; } = null!;
    public DbSet<Tag> Tags { get; set; } = null!;
    public DbSet<ReasonSuggestion> ReasonSuggestions { get; set; } = null!;
}

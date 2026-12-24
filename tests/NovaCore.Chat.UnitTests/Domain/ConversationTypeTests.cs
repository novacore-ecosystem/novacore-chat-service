using System.Reflection;

using NovaCore.Chat.Domain.Conversations;
using NovaCore.Chat.Domain.Conversations.Enums;

namespace NovaCore.Chat.UnitTests.Domain;

public class ConversationTypeTests
{
    [Fact]
    public void Type_has_no_public_setter()
    {
        var property = typeof(Conversation).GetProperty(nameof(Conversation.Type))!;

        property.SetMethod!.IsPublic.ShouldBeFalse();
    }

    [Fact]
    public void No_public_method_takes_a_conversation_type()
    {
        var methods = typeof(Conversation)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(x => x.GetParameters().Any(p => p.ParameterType == typeof(ConversationType)))
            .Select(x => x.Name)
            .ToArray();

        methods.ShouldBeEmpty();
    }

    [Fact]
    public void A_support_conversation_stays_support_through_its_life()
    {
        var staff = Guid.CreateVersion7();
        var conversation = Conversation.CreateSupport(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            ParticipantKind.Guest,
            Guid.CreateVersion7(),
            "Order");

        conversation.Accept(staff);
        conversation.Complete(staff, DateTime.UtcNow);

        conversation.Type.ShouldBe(ConversationType.Support);
    }
}

using System.Security.Cryptography;
using System.Text;

using NovaCore.Chat.Domain.Channels;
using NovaCore.Chat.Domain.Contacts;
using NovaCore.Chat.Infrastructure.Channels;

namespace NovaCore.Chat.UnitTests.Application.Channels;

public class ChannelSignatureVerifierTests
{
    private readonly ChannelSignatureVerifier _verifier = new();
    private readonly ChannelAccount _account = ChannelAccount.Create(
        ContactChannel.Zalo,
        "oa-1",
        "Shop",
        "app-1",
        "secret",
        "token",
        null);

    private static string Sign(string text)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();

    [Fact]
    public void The_signature_of_app_id_body_timestamp_and_secret_is_accepted()
    {
        var signature = Sign("app-1{body}123secret");

        _verifier.IsValid(_account, "{body}", "123", signature).ShouldBeTrue();
        _verifier.IsValid(_account, "{body}", "123", $"mac={signature}").ShouldBeTrue();
    }

    [Fact]
    public void A_changed_body_or_wrong_secret_is_rejected()
    {
        var signature = Sign("app-1{body}123secret");

        _verifier.IsValid(_account, "{other}", "123", signature).ShouldBeFalse();
        _verifier.IsValid(_account, "{body}", "123", "").ShouldBeFalse();
        _verifier.IsValid(_account, "{body}", "123", Sign("app-1{body}123wrong")).ShouldBeFalse();
    }
}

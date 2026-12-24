using System.Net;
using System.Text;

namespace NovaCore.Chat.UnitTests.Support;

/// <summary>
/// Answers calls with prepared bodies in order and keeps what it was asked
/// </summary>
/// <remarks>
/// The last answer repeats when the list runs out
/// </remarks>
public sealed class FakeHttpHandler(params string[] answers) : HttpMessageHandler
{
    private int _next;

    /// <summary>Requests received, with their bodies read</summary>
    public List<(HttpRequestMessage Request, string Body)> Calls { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken ct)
    {
        var body = request.Content is null
            ? string.Empty
            : await request.Content.ReadAsStringAsync(ct);
        Calls.Add((request, body));

        var answer = answers[Math.Min(_next, answers.Length - 1)];
        _next++;

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(answer, Encoding.UTF8, "application/json"),
        };
    }
}

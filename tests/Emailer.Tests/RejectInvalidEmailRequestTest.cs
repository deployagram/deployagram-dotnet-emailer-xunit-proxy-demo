using System.Net;
using Xunit;

namespace Emailer.Tests;

[Collection("Emailer")]
public sealed class RejectInvalidEmailRequestTest(EmailerApplicationFixture application) : IDisposable
{
    private const string MalformedJson = """{"email": "eddie@eddie.com" """;

    private readonly HttpClient _client = new() { BaseAddress = new Uri(application.BaseUrl) };
    private HttpResponseMessage? _response;

    [Fact]
    public async Task RejectsAnEmailThatIsNotValidJson()
    {
        await WhenMalformedJsonIsPosted();

        ThenTheResponseIsBadRequest();
    }

    [Fact]
    public async Task RejectsAnEmailRequestThatIsNotAPost()
    {
        await WhenTheEmailPathIsRequestedWithGet();

        ThenTheResponseIsMethodNotAllowed();
    }

    private async Task WhenMalformedJsonIsPosted()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, EmailerEnvironment.EmailPath)
        {
            Content = new StringContent(MalformedJson, System.Text.Encoding.UTF8, "application/json"),
        };
        _response = await _client.SendAsync(request);
    }

    private async Task WhenTheEmailPathIsRequestedWithGet() =>
        _response = await _client.GetAsync(EmailerEnvironment.EmailPath);

    private void ThenTheResponseIsBadRequest() =>
        Assert.Equal(HttpStatusCode.BadRequest, _response!.StatusCode);

    private void ThenTheResponseIsMethodNotAllowed() =>
        Assert.Equal(HttpStatusCode.MethodNotAllowed, _response!.StatusCode);

    public void Dispose()
    {
        _response?.Dispose();
        _client.Dispose();
    }
}

using Deployagram.XUnit;
using Xunit;

namespace Emailer.Tests;

[DeployagramConfig("proxy.namesOfSourceApps.Emailer/email", "ORG_ctm_01m33xaqvq0975h46w6bb18098:DontForget")]
[DeployagramConfig("proxy.proxiedAppNames.Emailer/email", "Emailer")]
[DeployagramConfig("proxy.proxiedApps.Emailer/email", "http://host.docker.internal:8080/Emailer/email")]
[Collection("Emailer")]
public sealed class ReceiveEmailTest(EmailerApplicationFixture application) : IDisposable
{
    private const string EmailJson = """
        {
          "email": "eddie@eddie.com",
          "subject": "Test email subject in here",
          "body": "Simple text email body"
        }
        """;

    private readonly HttpClient _client = new() { BaseAddress = new Uri(application.BaseUrl) };
    private HttpResponseMessage? _response;

    [Fact]
    public async Task AcceptsAnEmailRequest()
    {
        await WhenTheEmailIsPosted();

        ThenTheResponseIsNoContent();
        ThenTheResponseIsJson();
    }

    private async Task WhenTheEmailIsPosted()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, EmailerEnvironment.EmailPath)
        {
            Content = new StringContent(EmailJson, System.Text.Encoding.UTF8, "application/json"),
        };
        request.Headers.Accept.ParseAdd("application/json");
        _response = await _client.SendAsync(request);
    }

    private void ThenTheResponseIsNoContent() =>
        Assert.Equal(System.Net.HttpStatusCode.NoContent, _response!.StatusCode);

    private void ThenTheResponseIsJson() =>
        Assert.Contains("application/json", _response!.Content.Headers.ContentType?.ToString() ?? _response.Headers.ToString());

    public void Dispose()
    {
        _response?.Dispose();
        _client.Dispose();
    }
}

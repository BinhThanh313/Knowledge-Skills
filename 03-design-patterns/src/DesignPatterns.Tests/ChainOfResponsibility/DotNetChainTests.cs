using System.Net;
using System.Net.Http.Headers;
using DesignPatterns.ChainOfResponsibility;

namespace DesignPatterns.Tests.ChainOfResponsibility;

/// <summary>Chuỗi DelegatingHandler của HttpClient, với server giả ở cuối chuỗi.</summary>
public class DotNetChainTests
{
    private sealed class FakeServer : HttpMessageHandler
    {
        public HttpRequestMessage? LastRequest { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }

    private readonly FakeServer _server = new();
    private readonly HttpClient _client;

    public DotNetChainTests() =>
        _client = new HttpClient(new RequireTokenHandler
        {
            InnerHandler = new CorrelationIdHandler("abc") { InnerHandler = _server },
        });

    [Fact]
    public async Task GetAsync_WithoutToken_StopsChainWith401()
    {
        var response = await _client.GetAsync("http://localhost/");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Null(_server.LastRequest);
    }

    [Fact]
    public async Task GetAsync_WithToken_PassesThroughEveryHandler()
    {
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "token");

        var response = await _client.GetAsync("http://localhost/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["abc"], _server.LastRequest!.Headers.GetValues(CorrelationIdHandler.HeaderName));
    }
}

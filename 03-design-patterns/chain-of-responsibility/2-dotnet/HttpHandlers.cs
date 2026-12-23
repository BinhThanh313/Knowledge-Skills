using System.Net;

namespace DesignPatterns.ChainOfResponsibility;

/// <summary>Dừng chuỗi với 401 khi request chưa có token, không gọi tới server.</summary>
public sealed class RequireTokenHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken) =>
        request.Headers.Authorization is null
            ? Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized) { RequestMessage = request })
            : base.SendAsync(request, cancellationToken);
}

/// <summary>Gắn mã theo dõi rồi luôn chuyển tiếp.</summary>
public sealed class CorrelationIdHandler(string correlationId) : DelegatingHandler
{
    public const string HeaderName = "X-Correlation-Id";

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Add(HeaderName, correlationId);
        return base.SendAsync(request, cancellationToken);
    }
}

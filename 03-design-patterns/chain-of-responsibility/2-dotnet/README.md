# Chain of Responsibility trong .NET

- ASP.NET Core Middleware: gọi `next()` để chuyển tiếp, không gọi là dừng chuỗi (vd. trả 401).
- `DelegatingHandler` trong `HttpClient` (thêm header, retry, log).
- MediatR `IPipelineBehavior` (validate, log, transaction).

Ví dụ: tự viết `DelegatingHandler` cho `HttpClient`. Handler này dừng chuỗi khi thiếu token, nên request không tới server.

```csharp
public sealed class RequireTokenHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken) =>
        request.Headers.Authorization is null
            ? Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized) { RequestMessage = request })
            : base.SendAsync(request, cancellationToken);
}
```

Code: [`HttpHandlers.cs`](HttpHandlers.cs)

Test cho các ví dụ: [`DotNetChainTests.cs`](DotNetChainTests.cs)

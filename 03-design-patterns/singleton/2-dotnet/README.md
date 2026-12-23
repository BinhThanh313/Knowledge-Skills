# Singleton trong .NET

- DI lifetimes: `AddSingleton` (1 instance cả app: cache, `HttpClient`), `AddScoped` (1/request: `DbContext`), `AddTransient` (mới mỗi lần).
- `Lazy<T>`, `ArrayPool<T>.Shared`, `StringComparer.Ordinal`.
- Captive dependency: Singleton giữ Scoped (`DbContext`) gây lỗi đa luồng.

Ví dụ: test dưới kiểm tra ba lifetime của DI container.

| Lifetime | Cùng scope | Khác scope |
| --- | --- | --- |
| `Singleton` | cùng object | cùng object |
| `Scoped` | cùng object | khác object |
| `Transient` | khác object | khác object |

Bật `ValidateScopes` và `ValidateOnBuild` thì container báo lỗi captive dependency ngay khi khởi động:

```csharp
[Fact]
public void BuildServiceProvider_SingletonHoldsScoped_IsRejectedByValidation()
{
    var services = new ServiceCollection().AddScoped<Service>().AddSingleton<Holder>();
    var options = new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true };

    // Captive dependency: ValidateScopes phát hiện ngay khi build container.
    Assert.Throws<AggregateException>(() => services.BuildServiceProvider(options));
}
```

Test cho các ví dụ: [`DotNetSingletonTests.cs`](DotNetSingletonTests.cs)

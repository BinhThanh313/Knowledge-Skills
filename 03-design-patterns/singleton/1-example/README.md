# Singleton: ví dụ thực tế

## Vấn đề

Tài nguyên dùng chung (cấu hình, cache, pool) tạo nhiều bản sẽ tốn tài nguyên và lệch dữ liệu. Ví dụ đời thực: một quốc gia chỉ có một chính phủ chính thức.

```csharp
// Ngây thơ: không an toàn đa luồng (2 thread cùng qua null check sẽ tạo 2 instance)
public class AppConfig {
    private static AppConfig? _instance;
    private AppConfig() { }
    public static AppConfig Instance => _instance ??= new AppConfig();
}
```

![Một chính phủ cho mọi công dân và một AppConfig cho mọi thread](singleton.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Singleton | Chính phủ | `AppConfig` |
| Điểm truy cập | Cổng dịch vụ công | `AppConfig.Instance` |
| Client | Công dân, doanh nghiệp | Mọi thread, mọi class |

## Sơ đồ

```mermaid
classDiagram
    class AppConfig {
        -static Lazy~AppConfig~ LazyInstance
        -AppConfig()
        +static Instance AppConfig
    }
    AppConfig --> AppConfig : LazyInstance
```

Ba yếu tố bắt buộc: constructor `private`, field `static` giữ instance, property/method `static` truy cập. Dùng `sealed` để chặn lớp con.

## Code

```csharp
// Cách 1: Lazy<T> (khuyên dùng, thread-safe)
public sealed class AppConfig
{
    private static readonly Lazy<AppConfig> LazyInstance = new(() => new AppConfig());

    private AppConfig() { }

    public static AppConfig Instance => LazyInstance.Value;

    public DateTimeOffset LoadedAt { get; } = DateTimeOffset.UtcNow;
}

// Cách 2: double-checked locking
public sealed class LockedAppConfig
{
    private static readonly object Lock = new();
    private static volatile LockedAppConfig? _instance;

    private LockedAppConfig() { }

    public static LockedAppConfig Instance
    {
        get
        {
            if (_instance is not null) return _instance;

            lock (Lock)
            {
                return _instance ??= new LockedAppConfig();
            }
        }
    }
}
```

Code chạy được: [`AppConfig.cs`](AppConfig.cs)

## Unit test

Gọi `Instance` từ nhiều thread cùng lúc và kiểm tra tất cả nhận cùng một object.

```csharp
[Fact]
public async Task Instance_ManyThreads_IsSameObject()
{
    var instances = await Task.WhenAll(
        Enumerable.Range(0, TaskCount).Select(_ => Task.Run(() => AppConfig.Instance)));
    Assert.All(instances, instance => Assert.Same(AppConfig.Instance, instance));
}
```

Test đầy đủ: [`AppConfigTests.cs`](AppConfigTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test --filter "FullyQualifiedName~Tests.Singleton"
```

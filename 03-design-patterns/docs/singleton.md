# Singleton

Nhóm: Creational. Ý định: đảm bảo một class chỉ có một instance và cung cấp điểm truy cập toàn cục.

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

![Một chính phủ cho mọi công dân và một AppConfig cho mọi thread](images/singleton.svg)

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

Code chạy được: [`Singleton/AppConfig.cs`](../src/DesignPatterns/Singleton/AppConfig.cs)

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

Test đầy đủ: [`Singleton/AppConfigTests.cs`](../src/DesignPatterns.Tests/Singleton/AppConfigTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test src/DesignPatterns.sln --filter "FullyQualifiedName~Tests.Singleton"
```

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Đảm bảo duy nhất một instance, khởi tạo lười | Trạng thái toàn cục: khó test (vi phạm Independent), ẩn dependency (DIP) |
| Truy cập tiện | Vi phạm SRP; phải xử lý đa luồng |

Không dùng khi: có thể dùng DI container (`AddSingleton`). Tự viết Singleton dễ thành anti-pattern.

## Trong .NET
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

Test cho các ví dụ: [`Singleton/DotNetSingletonTests.cs`](../src/DesignPatterns.Tests/Singleton/DotNetSingletonTests.cs)

## Bài tập nâng cao
So sánh bộ đếm request toàn cục theo hai cách: (A) Singleton `Lazy<T>`, (B) `IRequestCounter` đăng ký `AddSingleton`.
- `Increment()` phải thread-safe (dùng `Interlocked.Increment`).
- Test 1.000 task gọi song song ra `Count == 1000`.
- Viết test cho `ReportService` dùng cả hai cách và kết luận vì sao nên chọn cách B.

<details>
<summary>Lời giải</summary>

- Code: [`Singleton/RequestCounters.cs`](../src/DesignPatterns/Singleton/RequestCounters.cs)
- Test: [`Singleton/RequestCounterTests.cs`](../src/DesignPatterns.Tests/Singleton/RequestCounterTests.cs)

```csharp
// Cách A: dependency bị giấu bên trong
public sealed class GlobalReportService
{
    public string CreateReport(string title)
    {
        GlobalRequestCounter.Instance.Increment();
        return $"Báo cáo: {title}";
    }
}

// Cách B: dependency lộ rõ ở constructor
public sealed class ReportService(IRequestCounter counter)
{
    public string CreateReport(string title)
    {
        counter.Increment();
        return $"Báo cáo: {title}";
    }
}
```

Kết luận: chọn cách B.

| | A: `Lazy<T>` | B: `AddSingleton` |
| --- | --- | --- |
| Dependency | Ẩn trong thân hàm | Thấy ngay ở constructor (DIP) |
| Thay bằng fake khi test | Không được | Được (`FakeCounter`) |
| Trạng thái giữa các test | Dùng chung, phải so với số đếm trước đó | Mỗi test một bộ đếm mới |
| Đảm bảo một instance | Class tự lo | Container lo, class chỉ lo việc đếm (SRP) |

Vì trạng thái dùng chung, test của cách A không thể đòi `Count == 1000` mà phải so `before + 1000`, và mọi test đụng tới bộ đếm phải nằm chung một class để không chạy song song.

</details>
